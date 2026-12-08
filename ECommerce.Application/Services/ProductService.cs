using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Application.Specifications;
using AutoMapper;

namespace ECommerce.Application.Services;

internal sealed class ProductService(IUnitOfWork unitOfWork, IMapper mapper) : IProductService
{
    public async Task<Result<PaginatedResult<ProductDto>>> GetProductsAsync(ProductSpecParams parameters, CancellationToken cancellationToken = default)
    {
        var repository = unitOfWork.GetRepository<Product, int>();
        var products = await repository.GetAllWithSpecAsync(new ProductsWithTypesAndBrandsSpecification(parameters), cancellationToken);
        var count = await repository.CountAsync(new ProductsCountSpecification(parameters), cancellationToken);
        var productDtos = mapper.Map<IReadOnlyList<ProductDto>>(products);
        return Result<PaginatedResult<ProductDto>>.Ok(new PaginatedResult<ProductDto>(parameters.PageIndex, parameters.PageSize, count, productDtos));
    }

    public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await unitOfWork.GetRepository<Product, int>().GetByIdWithSpecAsync(new ProductByIdWithTypesAndBrandsSpecification(id), cancellationToken);
        return product is null
            ? Result<ProductDto>.Fail(Error.NotFound("Product.NotFound", $"Product with id {id} was not found."))
            : Result<ProductDto>.Ok(mapper.Map<ProductDto>(product));
    }

    public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken cancellationToken = default)
    {
        var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(cancellationToken);
        return Result<IReadOnlyList<BrandDto>>.Ok(mapper.Map<IReadOnlyList<BrandDto>>(brands));
    }

    public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken cancellationToken = default)
    {
        var types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync(cancellationToken);
        return Result<IReadOnlyList<TypeDto>>.Ok(mapper.Map<IReadOnlyList<TypeDto>>(types));
    }
}
