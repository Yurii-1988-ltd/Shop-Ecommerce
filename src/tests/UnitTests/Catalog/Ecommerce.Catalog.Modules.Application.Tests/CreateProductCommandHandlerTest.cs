
using Ecommerce.Catalog.Modules.Application.Features.Products.CreateProduct;
using Ecommerce.Catalog.Modules.Domain.Entities;
using Ecommerce.Catalog.Modules.Domain.Repositories;
using Ecommerce.Shared.Contracts.IntegrationEvent;
using FluentAssertions;
using MassTransit;
using Moq;
using Xunit;

namespace Ecommerce.Catalog.Modules.Application.Tests;

public class CreateProductCommandHandlerTest
{
    [Fact]
    public async Task Handle_Should_Create_Product_And_Publish_Event()
    {
        // Arrange
        var repository = new Mock<IProductRepository>();
        var publishEndpoint = new Mock<IPublishEndpoint>();

        var handler = new CreateCatalogCommandHandler(
            repository.Object,
            publishEndpoint.Object);

        var command = new CreateCatalogCommand(
            "iPhone 16",
            "PRD-2026-004588",
            "Apple phone",
            "IPH16",
            1000m,
            "UAH",
            10,
            2);

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        repository.Verify(
            x => x.InsertAsync(
                It.Is<Product>(p =>
                    p.Sku == "IPH16" &&
                    p.StockQuantity == 10),
                It.IsAny<CancellationToken>()),
            Times.Once);

        publishEndpoint.Verify(
            x => x.Publish(
                It.Is<ProductCreatedIntegrationEvent>(e =>
                    e.ProductId == result.Value &&
                    e.SKU == "IPH16" &&
                    e.InitialQuantity == 10 &&
                    e.MinimumQuantity == 2),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
