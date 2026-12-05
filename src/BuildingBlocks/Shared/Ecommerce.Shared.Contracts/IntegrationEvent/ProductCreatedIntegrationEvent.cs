

namespace Ecommerce.Shared.Contracts.IntegrationEvent;

    public sealed record ProductCreatedIntegrationEvent(
        Guid ProductId,
        string SKU,
        int InitialQuantity,
        int MinimumQuantity
    );

