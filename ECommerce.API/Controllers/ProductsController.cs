using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs;
using ECommerce.Application.Specifications;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

public sealed class ProductsController(IProductService productService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(Result<PaginatedResult<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProducts([FromQuery] ProductSpecParams parameters, CancellationToken cancellationToken)
    {
        var result = await productService.GetProductsAsync(parameters, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Result<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<ProductDto>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProduct(int id, CancellationToken cancellationToken)
    {
        var result = await productService.GetProductByIdAsync(id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("brands")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<BrandDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllBrands(CancellationToken cancellationToken)
    {
        var result = await productService.GetAllBrandsAsync(cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("types")]
    [ProducesResponseType(typeof(Result<IReadOnlyList<TypeDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTypes(CancellationToken cancellationToken)
    {
        var result = await productService.GetAllTypesAsync(cancellationToken);
        return HandleResult(result);
    }
}
