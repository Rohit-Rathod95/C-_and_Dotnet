using EcommerceApp.DTOs.Categories;
using EcommerceApp.DTOs.Products;
using EcommerceApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers.Api;

/// <summary>Provides REST endpoints for catalog categories.</summary>
[ApiController]
[Route("api/categories")]
public sealed class CategoriesApiController : ApiControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public CategoriesApiController(
        ICategoryService categoryService,
        IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    /// <summary>Lists all categories with their associated product counts.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoryResponseDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await _categoryService.GetAllAsync(cancellationToken));
    }

    /// <summary>Returns a category and its associated product count.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoryResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<CategoryResponseDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return CreateProblem(StatusCodes.Status400BadRequest, "Bad Request", "Category ID must be positive.");
        }

        var category = await _categoryService.GetSummaryAsync(id, cancellationToken);
        return category is null
            ? CreateProblem(StatusCodes.Status404NotFound, "Not Found", "The requested category was not found.")
            : Ok(category);
    }

    /// <summary>Lists the products assigned to a category.</summary>
    [HttpGet("{id:int}/products")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<IReadOnlyList<ProductResponseDto>>> GetProducts(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return CreateProblem(StatusCodes.Status400BadRequest, "Bad Request", "Category ID must be positive.");
        }

        if (!await _categoryService.ExistsAsync(id, cancellationToken))
        {
            return CreateProblem(StatusCodes.Status404NotFound, "Not Found", "The requested category was not found.");
        }

        return Ok(await _productService.GetCategoryProductsAsync(id, cancellationToken));
    }

    /// <summary>Creates a category and returns its resource location.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(CategoryResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<CategoryResponseDto>> Create(
        CreateCategoryDto request,
        CancellationToken cancellationToken)
    {
        var result = await _categoryService.CreateAsync(
            new CategoryWriteData(request.Name),
            cancellationToken);
        if (!result.Succeeded)
        {
            return ToFailure(result);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value!.Id },
            result.Value);
    }

    /// <summary>Replaces the name of an existing category.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> Update(
        int id,
        UpdateCategoryDto request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return CreateProblem(StatusCodes.Status400BadRequest, "Bad Request", "Category ID must be positive.");
        }

        var result = await _categoryService.UpdateAsync(
            id,
            new CategoryWriteData(request.Name),
            cancellationToken);
        return result.Succeeded ? NoContent() : ToFailure(result);
    }

    /// <summary>Deletes an empty category without deleting any products.</summary>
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
            return CreateProblem(StatusCodes.Status400BadRequest, "Bad Request", "Category ID must be positive.");
        }

        var result = await _categoryService.DeleteAsync(id, cancellationToken);
        return result.Succeeded ? NoContent() : ToFailure(result);
    }
}
