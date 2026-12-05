using Ecommerce.Inventory.Modules.Application.Features.GetInventoryByProductIds;
using Ecommerce.Inventory.Modules.Application.Features.Responses;
using MediatR;

namespace Ecommerce.Inventory.Modules.Presentation.Inventory;

internal sealed class GetInventoryByProductIdsEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/inventories/by-product-ids", async (
            [AsParameters] GetInventoryByProductIdsRequest request,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var query = new GetInventoryByProductIdsQuery(
                request.ProductIds ?? Array.Empty<Guid>());

            var result = await sender.Send(
                query,
                cancellationToken);

            return result.IsSuccess
                ? Results.Ok(result.Value)
                : ApiResults.Problem(result);
        })
        .WithTags(Tags.Inventory)
        .WithName("GetInventoryByProductIds")
        .Produces<IReadOnlyCollection<InventoryStockDto>>()
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}

public sealed class GetInventoryByProductIdsRequest
{
    public Guid[]? ProductIds { get; set; }
}