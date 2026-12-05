
namespace Ecommerce.Inventory.Modules.Application.Features.Responses;

public sealed record InventoryStockDto(
    Guid ProductId,
    string SKU,
    int OnHandQuantity,
    int ReservedQuantity,
    int AvailableQuantity,
    int MinimumQuantity);
