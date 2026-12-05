using Ecommerce.Admin.ApiClients.Catalog.Models;
using Ecommerce.Admin.ApiClients.Inventories.Contracts;

using Ecommerce.Admin.Components.Shared;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Ecommerce.Admin.Components.Pages.Products;

public partial class Products : ComponentBase
{
    private string? _search;

    private MudTable<AdminProductListItem>? _table;

    private Uri? _catalogBaseAddress;
    [Inject]
    private IHttpClientFactory HttpClientFactory { get; set; } = default!;


    protected override void OnInitialized()
    {
        _catalogBaseAddress =
            HttpClientFactory.CreateClient("Catalog").BaseAddress;
    }

    private string? GetProductImageUrl(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return null;

        var imagePath = imageUrl.TrimStart('/');

        return _catalogBaseAddress is not null
            ? new Uri(_catalogBaseAddress, imagePath).ToString()
            : imagePath;
    }

    private async Task<TableData<AdminProductListItem>> LoadProductsAsync(
        TableState state,
        CancellationToken cancellationToken)
    {
        var page = state.Page + 1;
        var pageSize = state.PageSize;

        // 1. Получаем товары из Catalog.
        var result = await CatalogApi.GetProductsAsync(
            page,
            pageSize,
            _search,
            cancellationToken);

        if (result is null || result.Items.Count == 0)
        {
            return new TableData<AdminProductListItem>
            {
                Items = [],
                TotalItems = result?.TotalCount ?? 0
            };
        }

        // 2. Получаем ProductId текущей страницы.
        var productIds = result.Items
            .Select(x => x.Id)
            .ToArray();

        // 3. Получаем складские остатки из Inventory.
        var inventoryItems = await InventoryApi.GetByProductIdsAsync(
            productIds,
            cancellationToken);

        // 4. Индексируем остатки по ProductId.
        var inventoryByProductId = inventoryItems
            .GroupBy(x => x.ProductId)
            .ToDictionary(
                group => group.Key,
                group => group.First());

        // 5. Объединяем Catalog и Inventory.
        var products = result.Items
            .Select(product =>
            {
                inventoryByProductId.TryGetValue(
                    product.Id,
                    out var inventory);

                return MapProduct(product, inventory);
            })
            .ToList();

        return new TableData<AdminProductListItem>
        {
            Items = products,
            TotalItems = result.TotalCount
        };
    }

    private static AdminProductListItem MapProduct(
        ProductListItemResponse product,
        InventoryStockDto? inventory)
    {
        var stockStatus = GetStockStatus(inventory);

        return new AdminProductListItem(
            product.Id,
            product.Name,
            product.Sku,
            product.Description,
            product.Price,
            product.Currency,
            product.IsActive,
            product.ImageUrl,
            inventory?.OnHandQuantity,
            inventory?.ReservedQuantity,
            inventory?.AvailableQuantity,
            inventory?.MinimumQuantity,
            stockStatus);
    }

    private static ProductStockStatus GetStockStatus(
        InventoryStockDto? inventory)
    {
        if (inventory is null)
            return ProductStockStatus.InventoryMissing;

        if (inventory.AvailableQuantity <= 0)
            return ProductStockStatus.OutOfStock;

        if (inventory.AvailableQuantity <= inventory.MinimumQuantity)
            return ProductStockStatus.LowStock;

        return ProductStockStatus.InStock;
    }

    private void Details(Guid id)
    {
        Navigation.NavigateTo($"/products/{id}");
    }

    private void Edit(Guid id)
    {
        Navigation.NavigateTo($"/products/edit/{id}");
    }

    private async Task Delete(AdminProductListItem product)
    {
        var parameters = new DialogParameters
        {
            [nameof(ConfirmationDialog.Title)] = "Delete Product",
            [nameof(ConfirmationDialog.Message)] =
                $"Are you sure you want to delete '{product.Name}'?\n\nThis action cannot be undone."
        };

        var dialog = await DialogService.ShowAsync<ConfirmationDialog>(
            "Delete Product",
            parameters);

        var dialogResult = await dialog.Result;

        if (dialogResult is null || dialogResult.Canceled)
            return;

        await CatalogApi.DeleteAsync(product.Id);

        await Refresh();
    }

    private void OnSearchChanged(string? value)
    {
        _search = value;
        _table?.NavigateTo(0);
    }

    private async Task Refresh()
    {
        if (_table is not null)
            await _table.ReloadServerData();
    }
}