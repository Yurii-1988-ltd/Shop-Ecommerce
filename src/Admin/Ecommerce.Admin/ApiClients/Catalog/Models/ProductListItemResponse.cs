namespace Ecommerce.Admin.ApiClients.Catalog.Models;

public sealed record ProductListItemResponse(
    Guid Id,
    string Name,
    string Sku,
    string Description,
    decimal Price,
    string Currency,
    bool IsActive,
    string? ImageUrl);