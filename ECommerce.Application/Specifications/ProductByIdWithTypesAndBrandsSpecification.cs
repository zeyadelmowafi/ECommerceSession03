using ECommerce.Domain.Entities;
using ECommerce.Domain.Specifications;

namespace ECommerce.Application.Specifications;

public sealed class ProductByIdWithTypesAndBrandsSpecification : BaseSpecification<Product>
{
    public ProductByIdWithTypesAndBrandsSpecification(int id)
        : base(product => product.Id == id)
    {
        AddInclude(product => product.ProductBrand);
        AddInclude(product => product.ProductType);
    }
}
