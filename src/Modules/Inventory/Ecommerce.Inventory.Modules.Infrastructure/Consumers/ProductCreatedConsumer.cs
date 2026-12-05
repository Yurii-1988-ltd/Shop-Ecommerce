
using Ecommerce.Application.CQRS;
using Ecommerce.Inventory.Modules.Domain.Entities;
using Ecommerce.Inventory.Modules.Domain.Errors;

namespace Ecommerce.Inventory.Modules.Application.Features.CreateInventoryItem;

public sealed class CreateInventoryItemCommandHandler(
    IInventoryRepository repository,
    IInventoryUnitOfWork unitOfWork)
    : ICommandHandler<CreateInventoryItemCommand, Guid>
{
    public async Task<Result<Guid>> Handle(
        CreateInventoryItemCommand request,
        CancellationToken cancellationToken)
    {
        // Проверяем, существует ли складская запись для товара.
        var existing = await repository.GetByProductByIdAsync(
            request.ProductId,
            cancellationToken);

        if (existing is not null)
        {
            // Повторная доставка события для того же товара.
            if (!string.Equals(
                    existing.SKU,
                    request.SKU,
                    StringComparison.OrdinalIgnoreCase))
            {
                return InventoryErrors.SkuMismatch;
            }

            return Result.Success(existing.Id);
        }

        // Проверяем, не занят ли SKU другим товаром.
        var existingBySku = await repository.GetBySkuAsync(
            request.SKU,
            cancellationToken);

        if (existingBySku is not null)
            return InventoryErrors.SkuAlreadyExists;

        var result = InventoryItem.Create(
            request.ProductId,
            request.SKU,
            request.Quantity,
            request.MinimumQuantity);

        if (result.IsFailure)
            return result.Error;

        await repository.AddAsync(
            result.Value,
            cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(result.Value.Id);
    }
}
