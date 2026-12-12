using EcommerceApp.Models;

namespace EcommerceApp.ViewModels;

public class StorefrontViewModel
{
    public List<Product> Products { get; set; } = new();

    public List<Category> Categories { get; set; } = new();
}