

namespace Ecommerce.Catalog.Modules.Application.Responses;

public sealed record ProductListItemResponse(
    Guid Id,
    string ProductNumber,
    string Name,
    string Sku,
    decimal Price,
    string Currency,
    decimal? SalePrice,
    bool IsActive,
    string? ImageUrl);