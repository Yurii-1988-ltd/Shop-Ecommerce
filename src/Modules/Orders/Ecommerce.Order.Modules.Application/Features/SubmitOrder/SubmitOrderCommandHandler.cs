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

        var orderResult = order.Submit();
        if (orderResult.IsFailure)
            return orderResult;

        var totalAmountResult = order.GetTotalAmount();
        if (totalAmountResult.IsFailure)
            return Result.Failure(totalAmountResult.Error);

        var updateOrder = await repository.UpdateAsync(order, cancellationToken);
        if (updateOrder.IsFailure)
            return updateOrder;

        var integrationEvent = order.ToOrderCreatedEvent(totalAmountResult.Value.Amount);
        await publishEndpoint.Publish(integrationEvent, cancellationToken);

        return Result.Success();
    }
}