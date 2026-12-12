using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.ViewModels;

public class CategoryFormViewModel
{
    public int Id { get; set; }

    public bool IsNew => Id == 0;

    [Required(ErrorMessage = "Enter a category name.")]
    [StringLength(100, ErrorMessage = "The category name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;
}
