using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.DTOs.Categories;

/// <summary>Represents a category returned by the API.</summary>
public sealed record CategoryResponseDto(int Id, string Name, int ProductCount);

/// <summary>Contains the values required to create a category.</summary>
public sealed record CreateCategoryDto
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;
}

/// <summary>Contains the replacement values for an existing category.</summary>
public sealed record UpdateCategoryDto
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;
}
