
using Ecommerce.Domain.Domain;

namespace Ecommerce.Inventory.Modules.Domain.Errors;

public  class InventoryErrors
{
    public static Error NotEnoughStock
        => new Error("Not.Enough.Stock", "Not enough stock available.", ErrorType.Validation);
    public static Error InvalidQuantity
        => new Error("Invalid.Quantity", "Quantity must be greater than zero.", ErrorType.Validation);
        public static Error NotEnoughReservedStock=>
        new Error("Not.Enough.Reserved.Stock", "Not enough reserved stock available.", ErrorType.Validation);
    public static Error NotFound(Guid id)
        => new Error("Inventory.Item.Not.Found", $"Inventory item with ID '{id}' was not found.", ErrorType.NotFound);
    public static Error InvalidProductId
        => new Error("Invalid.ProductId", "ProductId con not be empty", ErrorType.Validation);
    public static Error InvalidSku
        => new Error("Invalid.Sku", "Sku is required", ErrorType.Validation);
    public static Error InvalidMinimumQuantity
        => new Error("Invalid.MinimumQuantity", " MinimumQuantity must be greater than zero.", ErrorType.Validation);
    public static Error ProductInventoryNotFound(Guid productId)
        => new Error("Product.Inventory.Not.Found", $"Inventory for product with ID '{productId}' was not found.", ErrorType.NotFound);
    public static Error AlreadyExists
     => new(
         "Inventory.AlreadyExists",
         "Inventory already exists.",
         ErrorType.Conflict);
    public static Error SkuAlreadyExists =>
    new("Inventory.SkuAlreadyExists",
        "An inventory item with this SKU already exists.",
        ErrorType.Conflict);

    public static Error SkuMismatch =>
        new("Inventory.SkuMismatch",
            "The SKU does not match the existing inventory item.",
            ErrorType.Conflict);
}
