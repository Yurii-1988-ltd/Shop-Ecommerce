
using Ecommerce.Catalog.Modules.Domain.Entities;
using Ecommerce.Domain.ValueObjects;
using Ecommerce.Shared.Contracts.IntegrationEvent;
using MassTransit;

namespace Ecommerce.Catalog.Modules.Application.Features.Products.CreateProduct;

public sealed class CreateCatalogCommandHandler(
    IProductRepository productRepository,
    IPublishEndpoint publishEndpoint)
    : ICommandHandler<CreateCatalogCommand, Guid>
{
    public async Task<Result<Guid>> Handle(
        CreateCatalogCommand request,
        CancellationToken cancellationToken)
    {
        var money = Money.Create(
            request.Price,
            request.Currency);

        if (money.IsFailure)
            return money.Error;

        var productResult = Product.Create(
            request.Name,
            request.ProductNumber,
            request.Sku,
            money.Value,
            request.Description,
            request.StockQuantity);

        if (productResult.IsFailure)
            return productResult.Error;

        var product = productResult.Value;

        await productRepository.InsertAsync(
            product,
            cancellationToken);

        await publishEndpoint.Publish(
           new ProductCreatedIntegrationEvent(
               product.Id,
               product.Sku,
               product.StockQuantity,
               request.MinimumQuantity),
           cancellationToken);

        return product.Id;
    }
}
