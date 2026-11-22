
using Ecommerce.Shared.Contracts.IntegrationEvent;

namespace Ecommerce.Order.Modules.Application.Mappings;

internal static class OrderIntegrationEventMapper
{
    public static OrderCreatedIntegrationEvent ToOrderCreatedEvent(
        this Domain.Entities.Order order,
        decimal totalAmount)
    {
        var items = order.Items
            .Select(item => item.ToOrderCreatedItemEvent())
            .ToArray();

        return new OrderCreatedIntegrationEvent(
            OrderId: order.Id,
            OrderNumber: order.OrderNumber,
            CustomerId: order.CustomerId,
            CustomerEmail: order.CustomerEmail,
            TotalAmount: totalAmount,
            Currency: order.Currency,
            Items: items,
            CreatedAtUtc: order.CreatedAtUtc);
    }

    public static OrderCreatedItemIntegrationEvent ToOrderCreatedItemEvent(
        this OrderItem item) =>
        new(
            ProductId: item.ProductId,
            ProductName: item.ProductName,
            Sku: item.SKU,
            UnitPrice: item.UnitPrice.Amount,
            Quantity: item.Quantity);
}
