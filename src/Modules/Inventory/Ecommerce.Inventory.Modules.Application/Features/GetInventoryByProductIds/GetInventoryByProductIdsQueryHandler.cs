
using Ecommerce.Inventory.Modules.Application.Features.Responses;


namespace  Ecommerce.Inventory.Modules.Application.Features.GetInventoryByProductIds;

internal sealed class GetInventoryByProductIdsQueryHandler(
    IInventoryRepository repository)
    : IQueryHandler<
        GetInventoryByProductIdsQuery,
        IReadOnlyCollection<InventoryStockDto>>
{
    public async Task<Result<IReadOnlyCollection<InventoryStockDto>>> Handle(
        GetInventoryByProductIdsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.ProductIds is null || request.ProductIds.Count == 0)
        {
            return Result.Success<IReadOnlyCollection<InventoryStockDto>>(
                Array.Empty<InventoryStockDto>());
        }

        var productIds = request.ProductIds
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToArray();

        if (productIds.Length == 0)
        {
            return Result.Success<IReadOnlyCollection<InventoryStockDto>>(
                Array.Empty<InventoryStockDto>());
        }

        var items = await repository.GetByProductIdsAsync(
            productIds,
            cancellationToken);

        IReadOnlyCollection<InventoryStockDto> response = items
            .Select(item => new InventoryStockDto(
                item.ProductId,
                item.SKU,
                item.OnHandQuantity,
                item.ReservedQuantity,
                item.AvailableQuantity,
                item.MinimumQuantity))
            .ToArray();

        return Result.Success(response);
    }
}