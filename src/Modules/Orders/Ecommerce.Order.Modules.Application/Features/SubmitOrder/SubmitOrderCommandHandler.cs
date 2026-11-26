using Ecommerce.Order.Modules.Application.Mappings;
using MassTransit;

namespace Ecommerce.Order.Modules.Application.Features.SubmitOrder;

internal sealed class SubmitOrderCommandHandler(
    IOrderRepository repository,
    IPublishEndpoint publishEndpoint)
    : ICommandHandler<SubmitOrderCommand>
{
    public async Task<Result> Handle(
        SubmitOrderCommand request,
        CancellationToken cancellationToken)
    {
        if (request.OrderId == Guid.Empty)
            return OrderErrors.GuidEmpty;

        var order = await repository.GetByIdAsync(request.OrderId);

        if (order is null)
            return OrderErrors.NotFound(request.OrderId);

        // 1. Submit order: Draft -> Pending
        var submitResult = order.Submit();

        if (submitResult.IsFailure)
            return submitResult;

        // 2. Calculate products total
        var itemsTotalResult = order.GetTotalAmount();

        if (itemsTotalResult.IsFailure)
            return Result.Failure(itemsTotalResult.Error);

        // 3. Add shipping cost
        var totalAmountResult = itemsTotalResult.Value.Add(order.ShippingCost);

        if (totalAmountResult.IsFailure)
            return Result.Failure(totalAmountResult.Error);

        // 4. Persist order
        var updateResult = await repository.UpdateAsync(
            order,
            cancellationToken);

        if (updateResult.IsFailure)
            return updateResult;

        // 5. Create integration event
        var integrationEvent = order.ToOrderCreatedEvent(
            totalAmountResult.Value);

        // 6. Publish event
        await publishEndpoint.Publish(
            integrationEvent,
            cancellationToken);

        return Result.Success();
    }
}