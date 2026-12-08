using ECommerce.Domain.Entities;
using ECommerce.Domain.Specifications;

namespace ECommerce.Application.Specifications;

public sealed class ProductsWithTypesAndBrandsSpecification : BaseSpecification<Product>
{
    public ProductsWithTypesAndBrandsSpecification(ProductSpecParams parameters)
        : base(product =>
            (!parameters.BrandId.HasValue || product.BrandId == parameters.BrandId.Value) &&
            (!parameters.TypeId.HasValue || product.TypeId == parameters.TypeId.Value) &&
            (string.IsNullOrWhiteSpace(parameters.Search) || product.Name.ToLower().Contains(parameters.Search.Trim().ToLower())))
    {
        AddInclude(product => product.ProductBrand);
        AddInclude(product => product.ProductType);
        ApplySort(parameters.Sort);
        var skip = (int)Math.Min((long)(parameters.PageIndex - 1) * parameters.PageSize, int.MaxValue);
        ApplyPaging(skip, parameters.PageSize);
    }

    private void ApplySort(string? sort)
    {
        switch ((sort ?? string.Empty).Trim().ToLowerInvariant())
        {
            case "namedesc":
                ApplyOrderByDescending(product => product.Name);
                break;
            case "priceasc":
            case "price":
                ApplyOrderBy(product => product.Price);
                break;
            case "pricedesc":
                ApplyOrderByDescending(product => product.Price);
                break;
            default:
                ApplyOrderBy(product => product.Name);
                break;
        }
    }
}
