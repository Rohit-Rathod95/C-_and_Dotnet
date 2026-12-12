using EcommerceApp.DTOs.Common;
using EcommerceApp.DTOs.Products;
using EcommerceApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers.Api;

/// <summary>Provides REST endpoints for catalog products.</summary>
[ApiController]
[Route("api/products")]
public sealed class ProductsApiController : ApiControllerBase
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductsApiController(
        IProductService productService,
        ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    /// <summary>Lists products with optional filters, sorting, and pagination.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<PagedResponse<ProductResponseDto>>> GetAll(
        [FromQuery] ProductListQueryDto query,
        CancellationToken cancellationToken)
    {
        if (query.CategoryId.HasValue &&
            !await _categoryService.ExistsAsync(query.CategoryId.Value, cancellationToken))
        {
            return CreateValidationProblem(
                nameof(query.CategoryId),
                "The selected category does not exist.");
        }

        return Ok(await _productService.GetPageAsync(query, cancellationToken));
    }

    /// <summary>Returns a product by its identifier.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<ProductResponseDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return CreateProblem(StatusCodes.Status400BadRequest, "Bad Request", "Product ID must be positive.");
        }

        var product = await _productService.GetApiProductAsync(id, cancellationToken);
        return product is null
            ? CreateProblem(StatusCodes.Status404NotFound, "Not Found", "The requested product was not found.")
            : Ok(product);
    }

    /// <summary>Creates a product and returns its representation and resource location.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<ProductResponseDto>> Create(
        CreateProductDto request,
        CancellationToken cancellationToken)
    {
        var result = await _productService.CreateAsync(
            new ProductWriteData(
                request.Name,
                request.Description,
                request.Price,
                request.StockQuantity,
                request.ImageUrl,
                request.CategoryId),
            cancellationToken);

        if (!result.Succeeded)
        {
            return ToFailure(result);
        }

        var createdProduct = await _productService.GetApiProductAsync(
            result.Value!.Id,
            cancellationToken);
        if (createdProduct is null)
        {
            return CreateProblem(
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "The product was created but could not be retrieved.");
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdProduct.Id },
            createdProduct);
    }

    /// <summary>Replaces all editable values for an existing product.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Update(
        int id,
        UpdateProductDto request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return CreateProblem(StatusCodes.Status400BadRequest, "Bad Request", "Product ID must be positive.");
        }

        var result = await _productService.UpdateAsync(
            id,
            new ProductWriteData(
                request.Name,
                request.Description,
                request.Price,
                request.StockQuantity,
                request.ImageUrl,
                request.CategoryId),
            cancellationToken);

        return result.Succeeded ? NoContent() : ToFailure(result);
    }

    /// <summary>Deletes a product that is not referenced by an order.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return CreateProblem(StatusCodes.Status400BadRequest, "Bad Request", "Product ID must be positive.");
        }

        var result = await _productService.DeleteAsync(id, cancellationToken);
        return result.Succeeded ? NoContent() : ToFailure(result);
    }
}
