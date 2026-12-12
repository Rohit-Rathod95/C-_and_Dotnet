using EcommerceApp.Models;

namespace EcommerceApp.ViewModels;

public class OrderDetailsViewModel
{
    public Order Order { get; set; } = null!;

    public List<OrderStatus> AllowedNextStatuses { get; set; } = new();
}
