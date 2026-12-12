using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.DTOs.Products;

/// <summary>Contains the values required to create a product.</summary>
public sealed record CreateProductDto
{
    [Required, StringLength(150)]
    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price { get; init; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; init; }

    [Url]
    public string? ImageUrl { get; init; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; init; }
}

/// <summary>Contains the replacement values for an existing product.</summary>
public sealed record UpdateProductDto
{
    [Required, StringLength(150)]
    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price { get; init; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; init; }

    [Url]
    public string? ImageUrl { get; init; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; init; }
}

/// <summary>Contains product filters, sort options, and page selection.</summary>
public sealed record ProductListQueryDto : IValidatableObject
{
    [StringLength(150)]
    public string? Search { get; init; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; init; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? MinPrice { get; init; }

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? MaxPrice { get; init; }

    public bool? InStock { get; init; }

    [Range(1, 21474836)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 10;

    public string SortBy { get; init; } = "name";

    public string SortOrder { get; init; } = "asc";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MinPrice.HasValue && MaxPrice.HasValue && MinPrice > MaxPrice)
        {
            yield return new ValidationResult(
                "Minimum price cannot be greater than maximum price.",
                new[] { nameof(MinPrice), nameof(MaxPrice) });
        }

        if (!new[] { "name", "price", "id", "stock" }
            .Contains(SortBy, StringComparer.OrdinalIgnoreCase))
        {
            yield return new ValidationResult(
                "SortBy must be one of: name, price, id, stock.",
                new[] { nameof(SortBy) });
        }

        if (!new[] { "asc", "desc" }.Contains(SortOrder, StringComparer.OrdinalIgnoreCase))
        {
            yield return new ValidationResult(
                "SortOrder must be asc or desc.",
                new[] { nameof(SortOrder) });
        }
    }
}
