

using Ecommerce.Inventory.Modules.Application.Features.Responses;

namespace Ecommerce.Inventory.Modules.Application.Features.GetInventoryByProductIds;

public sealed record GetInventoryByProductIdsQuery(
    IReadOnlyCollection<Guid> ProductIds): IQuery<IReadOnlyCollection<InventoryStockDto>>;
