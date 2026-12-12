namespace EcommerceApp.Services;

public sealed record OrderCreateData(
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    IReadOnlyList<OrderItemSelection> Items);

public sealed record OrderItemSelection(
    int ProductId,
    int Quantity,
    int Index,
    string CollectionName);
