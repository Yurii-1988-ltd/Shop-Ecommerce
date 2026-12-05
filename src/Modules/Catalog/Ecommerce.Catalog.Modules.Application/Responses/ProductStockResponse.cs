

namespace Ecommerce.Catalog.Modules.Application.Responses;

public sealed record ProductStockResponse(
    Guid ProductId,
    string SKU,
    int OnHandQuantity,
    int ReservedQuantity,
    int AvailableQuantity,
    int MinimumQuantity);
