namespace EcommerceApp.Services;

public sealed record ProductWriteData(
    string? Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    string? ImageUrl,
    int CategoryId);
