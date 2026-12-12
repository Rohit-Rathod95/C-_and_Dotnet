using EcommerceApp.Models;

namespace EcommerceApp.ViewModels;

public class OrderIndexViewModel
{
    public List<Order> Orders { get; set; } = new();

    public OrderStatus? Status { get; set; }
}
