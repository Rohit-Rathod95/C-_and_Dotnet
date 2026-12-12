using System.ComponentModel.DataAnnotations;
using EcommerceApp.Models;

namespace EcommerceApp.DTOs.Orders;

/// <summary>Represents the customer and total information for an order.</summary>
public sealed record OrderSummaryDto(
    int Id,
    string CustomerName,
    string CustomerEmail,
    DateTimeOffset OrderDate,
    OrderStatus Status,
    decimal TotalAmount);

/// <summary>Represents a purchased product and its historical price.</summary>
public sealed record OrderItemResponseDto(
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);

/// <summary>Represents an order and its stored purchase details.</summary>
public sealed record OrderDetailsDto(
    int Id,
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    DateTimeOffset OrderDate,
    OrderStatus Status,
    IReadOnlyList<OrderItemResponseDto> Items,
    decimal TotalAmount);

/// <summary>Contains validated customer information and item selections for an order.</summary>
public sealed record CreateOrderDto
{
    [Required, StringLength(100)]
    public string CustomerName { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string CustomerEmail { get; init; } = string.Empty;

    [Required, StringLength(300)]
    public string ShippingAddress { get; init; } = string.Empty;

    [Required, MinLength(1)]
    public List<CreateOrderItemDto> Items { get; init; } = new();
}

/// <summary>Contains a product identifier and quantity for a new order.</summary>
public sealed record CreateOrderItemDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }
}

/// <summary>Contains filters and pagination settings for order listings.</summary>
public sealed record OrderListQueryDto : IValidatableObject
{
    [EnumDataType(typeof(OrderStatus))]
    public OrderStatus? Status { get; init; }

    [StringLength(150)]
    public string? CustomerSearch { get; init; }

    public DateTimeOffset? FromDate { get; init; }

    public DateTimeOffset? ToDate { get; init; }

    [Range(1, 21474836)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 10;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FromDate.HasValue && ToDate.HasValue && FromDate > ToDate)
        {
            yield return new ValidationResult(
                "FromDate cannot be later than ToDate.",
                new[] { nameof(FromDate), nameof(ToDate) });
        }

        if (Status.HasValue && !Enum.IsDefined(typeof(OrderStatus), Status.Value))
        {
            yield return new ValidationResult(
                "Status must be a defined order status.",
                new[] { nameof(Status) });
        }
    }
}

/// <summary>Requests a valid order status transition.</summary>
public sealed record UpdateOrderStatusDto
{
    [EnumDataType(typeof(OrderStatus))]
    [Required]
    public OrderStatus? Status { get; init; }

    /// <summary>Confirms that cancellation restores inventory and does not issue a refund.</summary>
    public bool ConfirmCancellation { get; init; }
}
