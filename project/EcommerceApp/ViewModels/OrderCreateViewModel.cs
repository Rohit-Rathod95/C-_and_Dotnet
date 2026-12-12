using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.ViewModels;

public class OrderCreateViewModel
{
    [Required(ErrorMessage = "Enter the customer's name.")]
    [StringLength(100, ErrorMessage = "The customer's name cannot exceed 100 characters.")]
    [Display(Name = "Customer name")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter the customer's email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(150, ErrorMessage = "The email address cannot exceed 150 characters.")]
    [Display(Name = "Customer email")]
    public string CustomerEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a shipping address.")]
    [StringLength(300, ErrorMessage = "The shipping address cannot exceed 300 characters.")]
    [Display(Name = "Shipping address")]
    public string ShippingAddress { get; set; } = string.Empty;

    public List<OrderLineViewModel> Lines { get; set; } = new();
}
