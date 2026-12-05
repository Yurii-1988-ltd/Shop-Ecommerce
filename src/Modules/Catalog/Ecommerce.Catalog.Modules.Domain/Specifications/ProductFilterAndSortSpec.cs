
using Ardalis.Specification;
using Ecommerce.Catalog.Modules.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Catalog.Modules.Domain.Specifications;

public sealed class ProductFilterAndSortSpec : Specification<Product>
{
    public ProductFilterAndSortSpec(
        Guid? categoryId = null,
        Guid? brandId = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        bool inStockOnly = false,
        ProductSortOptions? sortOption = ProductSortOptions.Relevance,
        int page = 1,
        int pageSize = 12)
    {
        Query.Where(p => p.IsActive);

        if (categoryId.HasValue)
            Query.Where(p => p.CategoryId == categoryId.Value);

        if (brandId.HasValue)
            Query.Where(p => p.BrandId == brandId.Value);

        if (minPrice.HasValue)
        {
            Query.Where(p =>
                (p.SalePrice != null
                    ? p.SalePrice.Amount
                    : p.Price.Amount) >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            Query.Where(p =>
                (p.SalePrice != null
                    ? p.SalePrice.Amount
                    : p.Price.Amount) <= maxPrice.Value);
        }


        switch (sortOption)
        {
            case ProductSortOptions.PriceAsc:
                Query.OrderBy(p =>
                    p.SalePrice != null
                        ? p.SalePrice.Amount
                        : p.Price.Amount);
                break;

            case ProductSortOptions.PriceDesc:
                Query.OrderByDescending(p =>
                    p.SalePrice != null
                        ? p.SalePrice.Amount
                        : p.Price.Amount);
                break;

            case ProductSortOptions.Newest:
            case ProductSortOptions.Relevance:
            default:
                Query.OrderByDescending(p => p.CreatedAtUtc);
                break;
        }

        Query.Include(p => p.Images);

        if (page > 0 && pageSize > 0)
        {
            Query.Skip((page - 1) * pageSize)
                 .Take(pageSize);
        }
    }
}
