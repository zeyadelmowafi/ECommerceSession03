using ECommerce.Application.Common;
using ECommerce.Application.DTOs;
using ECommerce.Application.Specifications;

namespace ECommerce.Application.Contracts;

public interface IProductService
{
    Task<Result<PaginatedResult<ProductDto>>> GetProductsAsync(ProductSpecParams parameters, CancellationToken ct = default);
    Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);
}
