using ECommerce.Domain.Entities;
using ECommerce.Domain.Specifications;

namespace ECommerce.Application.Specifications;

public sealed class ProductsCountSpecification : BaseSpecification<Product>
{
    public ProductsCountSpecification(ProductSpecParams parameters)
        : base(product =>
            (!parameters.BrandId.HasValue || product.BrandId == parameters.BrandId.Value) &&
            (!parameters.TypeId.HasValue || product.TypeId == parameters.TypeId.Value) &&
            (string.IsNullOrWhiteSpace(parameters.Search) || product.Name.ToLower().Contains(parameters.Search.Trim().ToLower())))
    {
    }
}
