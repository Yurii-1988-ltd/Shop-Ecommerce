namespace Ecommerce.Admin.ApiClients.Catalog.Models;

public sealed record AdminProductListItem(
    Guid Id,
    string Name,
    string Sku,
    string Description,
    decimal Price,
    string Currency,
    bool IsActive,
    string? ImageUrl,
    int? OnHandQuantity,
    int? ReservedQuantity,
    int? AvailableQuantity,
    int? MinimumQuantity,
    ProductStockStatus StockStatus);
