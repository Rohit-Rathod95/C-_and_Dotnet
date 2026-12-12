using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.ViewModels;

public class ProductFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    public bool IsNew => Id == 0;

    [Required(ErrorMessage = "Enter a product name.")]
    [StringLength(150, ErrorMessage = "The product name cannot exceed 150 characters.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ErrorMessage = "Enter a price greater than zero with no more than two decimal places.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
    public int StockQuantity { get; set; }

    [Url(ErrorMessage = "Enter a valid image URL.")]
    public string? ImageUrl { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a category.")]
    public int CategoryId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Price != decimal.Round(Price, 2))
        {
            yield return new ValidationResult(
                "Price can have no more than two decimal places.",
                new[] { nameof(Price) });
        }
    }
}