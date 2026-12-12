using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EcommerceApp.ViewModels;

public class OrderLineViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a valid product.")]
    public int ProductId { get; set; }

    [BindNever]
    public string ProductName { get; set; } = string.Empty;

    [BindNever]
    public decimal UnitPrice { get; set; }

    [BindNever]
    public int AvailableStock { get; set; }

    public int Quantity { get; set; }
}
