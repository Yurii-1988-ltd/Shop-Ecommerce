namespace Ecommerce.Inventory.Modules.Infrastructure.Repositories;

public sealed class InventoryRepository
    : IInventoryRepository
{
    private readonly InventoryContext context;

    public InventoryRepository(InventoryContext context)
    {
        this.context = context;
    }

    public async Task<InventoryItem?> GetAsync(
        Guid inventoryItemId,
        CancellationToken cancellationToken = default)
    {
        return await context.Inventories
            .FirstOrDefaultAsync(
                x => x.Id == inventoryItemId,
                cancellationToken);
    }

    public async Task AddAsync(
        InventoryItem inventoryItem,
        CancellationToken cancellationToken = default)
    {
        await context.Inventories.AddAsync(
            inventoryItem,
            cancellationToken);
    }

    public async Task<InventoryItem?> GetByProductByIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await context.Inventories
            .FirstOrDefaultAsync(
                x => x.ProductId == productId,
                cancellationToken);
    }
    public async Task<InventoryItem?> GetBySkuAsync(
    string sku,
    CancellationToken cancellationToken = default)
    {
        return await context.Inventories
            .FirstOrDefaultAsync(
                x => x.SKU == sku,
                cancellationToken);
    }
    public async Task<IReadOnlyCollection<InventoryItem>> GetByProductIdsAsync(
    IReadOnlyCollection<Guid> productIds,
    CancellationToken cancellationToken = default)
    {
        return await context.Inventories
            .AsNoTracking()
            .Where(x => productIds.Contains(x.ProductId))
            .ToListAsync(cancellationToken);
    }
}