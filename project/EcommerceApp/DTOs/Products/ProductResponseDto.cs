namespace EcommerceApp.DTOs.Products;

/// <summary>Represents a product returned by the API.</summary>
public sealed record ProductResponseDto(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    string? ImageUrl,
    int CategoryId,
    string? CategoryName);
