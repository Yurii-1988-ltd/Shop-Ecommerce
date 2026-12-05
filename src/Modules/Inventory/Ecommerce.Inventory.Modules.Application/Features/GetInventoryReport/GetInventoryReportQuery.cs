

using Ecommerce.Inventory.Modules.Application.Features.Responses;

namespace Ecommerce.Inventory.Modules.Application.Features.GetInventoryReport;

public sealed record GetInventoryReportQuery : IQuery<IReadOnlyList<InventoryReportItem>>;

