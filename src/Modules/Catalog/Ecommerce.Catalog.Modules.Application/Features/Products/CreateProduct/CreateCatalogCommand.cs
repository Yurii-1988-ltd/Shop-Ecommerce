namespace Ecommerce.Catalog.Modules.Application.Features.Products.CreateProduct;

public sealed record CreateCatalogCommand(
    string Name,
    string ProductNumber,
    string Description,
    string Sku,
    decimal Price,
    string Currency,
    int StockQuantity = 0,
    int MinimumQuantity = 0
) : ICommand<Guid>;