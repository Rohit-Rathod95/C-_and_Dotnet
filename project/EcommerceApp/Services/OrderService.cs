using System.Data;
using EcommerceApp.Data;
using EcommerceApp.DTOs.Common;
using EcommerceApp.DTOs.Orders;
using EcommerceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Services;

public sealed class OrderService : IOrderService
{
    private const decimal MaximumOrderAmount = 9999999999999999.99m;

    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResponse<OrderSummaryDto>> GetPageAsync(
        OrderListQueryDto request,
        CancellationToken cancellationToken)
    {
        IQueryable<Order> query = _context.Orders.AsNoTracking();

        if (request.Status.HasValue)
        {
            query = query.Where(order => order.Status == request.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.CustomerSearch))
        {
            var search = request.CustomerSearch.Trim();
            query = query.Where(order =>
                order.CustomerName.Contains(search) ||
                order.CustomerEmail.Contains(search));
        }

        if (request.FromDate.HasValue)
        {
            var fromDateUtc = request.FromDate.Value.UtcDateTime;
            query = query.Where(order => order.OrderDate >= fromDateUtc);
        }

        if (request.ToDate.HasValue)
        {
            var toDateUtc = request.ToDate.Value.UtcDateTime;
            query = query.Where(order => order.OrderDate <= toDateUtc);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var projections = await query
            .OrderByDescending(order => order.OrderDate)
            .ThenByDescending(order => order.Id)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(order => new
            {
                order.Id,
                order.CustomerName,
                order.CustomerEmail,
                order.OrderDate,
                order.Status,
                order.TotalAmount
            })
            .ToListAsync(cancellationToken);

        var items = projections
            .Select(order => new OrderSummaryDto(
                order.Id,
                order.CustomerName,
                order.CustomerEmail,
                ToUtcDateTimeOffset(order.OrderDate),
                order.Status,
                order.TotalAmount))
            .ToList();

        return new PagedResponse<OrderSummaryDto>(
            items,
            request.Page,
            request.PageSize,
            totalCount,
            totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)request.PageSize));
    }

    public async Task<OrderDetailsDto?> GetDetailsAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(item => item.OrderItems)
                .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (order is null)
        {
            return null;
        }

        var items = order.OrderItems
            .Select(item => new OrderItemResponseDto(
                item.ProductId,
                item.Product?.Name ?? "Unavailable product",
                item.Quantity,
                item.UnitPrice,
                item.Quantity * item.UnitPrice))
            .ToList();

        return new OrderDetailsDto(
            order.Id,
            order.CustomerName,
            order.CustomerEmail,
            order.ShippingAddress,
            ToUtcDateTimeOffset(order.OrderDate),
            order.Status,
            items,
            order.TotalAmount);
    }

    public async Task<ServiceOperationResult<int>> CreateAsync(
        OrderCreateData data,
        CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var errors = new List<ServiceError>();
        if (data.Items.Count == 0)
        {
            errors.Add(new ServiceError("Items", "Select at least one product to place an order."));
        }

        var duplicateProductIds = data.Items
            .GroupBy(item => item.ProductId)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet();

        for (var index = 0; index < data.Items.Count; index++)
        {
            var item = data.Items[index];
            var prefix = $"{item.CollectionName}[{item.Index}]";

            if (item.ProductId <= 0)
            {
                errors.Add(new ServiceError($"{prefix}.ProductId", "Select a valid product."));
            }

            if (item.Quantity < 0)
            {
                errors.Add(new ServiceError($"{prefix}.Quantity", "Quantity cannot be negative."));
            }
            else if (item.Quantity > 0 && duplicateProductIds.Contains(item.ProductId))
            {
                errors.Add(new ServiceError(
                    $"{prefix}.ProductId",
                    "A product can only be listed once in an order."));
            }
        }

        var selectedItems = data.Items
            .Where(item => item.Quantity > 0 && item.ProductId > 0)
            .ToList();

        if (selectedItems.Count == 0 && !errors.Any(error => error.Field == "Items"))
        {
            errors.Add(new ServiceError("Items", "Select at least one product to place an order."));
        }

        if (errors.Count > 0)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new ServiceOperationResult<int>(
                ServiceFailureKind.Validation,
                default,
                errors);
        }

        var productIds = selectedItems
            .Select(item => item.ProductId)
            .Distinct()
            .ToArray();
        var products = await _context.Products
            .Where(product => productIds.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id, cancellationToken);

        var conflictErrors = new List<ServiceError>();
        var validationErrors = new List<ServiceError>();
        var orderTotal = 0m;

        foreach (var item in selectedItems)
        {
            var prefix = $"{item.CollectionName}[{item.Index}]";
            if (!products.TryGetValue(item.ProductId, out var product))
            {
                validationErrors.Add(new ServiceError(
                    $"{prefix}.ProductId",
                    "This product is no longer available. Refresh and try again."));
                continue;
            }

            if (product.StockQuantity < item.Quantity)
            {
                conflictErrors.Add(new ServiceError(
                    $"{prefix}.Quantity",
                    $"Only {product.StockQuantity} unit(s) are currently available."));
                continue;
            }

            if (product.Price <= 0)
            {
                conflictErrors.Add(new ServiceError(
                    $"{prefix}.Quantity",
                    "This product cannot be ordered because its current price is invalid."));
                continue;
            }

            var lineTotal = product.Price * item.Quantity;
            if (lineTotal > MaximumOrderAmount ||
                orderTotal > MaximumOrderAmount - lineTotal)
            {
                validationErrors.Add(new ServiceError(
                    $"{prefix}.Quantity",
                    "The order total exceeds the supported amount."));
                continue;
            }

            orderTotal += lineTotal;
        }

        if (conflictErrors.Count > 0 || validationErrors.Count > 0)
        {
            await transaction.RollbackAsync(cancellationToken);
            return conflictErrors.Count > 0
                ? new ServiceOperationResult<int>(
                    ServiceFailureKind.Conflict,
                    default,
                    conflictErrors.Concat(validationErrors).ToList())
                : new ServiceOperationResult<int>(
                    ServiceFailureKind.Validation,
                    default,
                    validationErrors);
        }

        var order = new Order
        {
            CustomerName = data.CustomerName.Trim(),
            CustomerEmail = data.CustomerEmail.Trim(),
            ShippingAddress = data.ShippingAddress.Trim(),
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            TotalAmount = orderTotal
        };

        foreach (var item in selectedItems)
        {
            var product = products[item.ProductId];
            order.OrderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
            product.StockQuantity -= item.Quantity;
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return ServiceOperationResult<int>.Success(order.Id);
    }

    public async Task<ServiceOperationResult<int>> UpdateStatusAsync(
        int id,
        OrderStatus requestedStatus,
        bool confirmCancellation,
        CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var order = await _context.Orders
            .Include(item => item.OrderItems)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (order is null)
        {
            return ServiceOperationResult<int>.NotFound();
        }

        if (!Enum.IsDefined(typeof(OrderStatus), requestedStatus))
        {
            await transaction.RollbackAsync(cancellationToken);
            return ServiceOperationResult<int>.Conflict("Select a valid order status.");
        }

        var allowedStatuses = GetAllowedNextStatuses(order.Status);
        if (!allowedStatuses.Contains(requestedStatus))
        {
            await transaction.RollbackAsync(cancellationToken);
            var message = order.Status == requestedStatus
                ? "The order already has this status."
                : $"The order cannot move from {order.Status} to {requestedStatus}.";
            return ServiceOperationResult<int>.Conflict(message);
        }

        if (requestedStatus == OrderStatus.Cancelled)
        {
            if (!confirmCancellation)
            {
                await transaction.RollbackAsync(cancellationToken);
                return ServiceOperationResult<int>.Conflict(
                    "Confirm that cancellation restores inventory and does not issue a refund.");
            }

            var inventoryError = await RestoreInventoryAsync(order, cancellationToken);
            if (inventoryError is not null)
            {
                await transaction.RollbackAsync(cancellationToken);
                return ServiceOperationResult<int>.Conflict(inventoryError);
            }
        }

        order.Status = requestedStatus;
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return ServiceOperationResult<int>.Success(order.Id);
    }

    public IReadOnlyList<OrderStatus> GetAllowedNextStatuses(OrderStatus currentStatus)
    {
        return currentStatus switch
        {
            OrderStatus.Pending => new[] { OrderStatus.Confirmed, OrderStatus.Cancelled },
            OrderStatus.Confirmed => new[] { OrderStatus.Processing, OrderStatus.Cancelled },
            OrderStatus.Processing => new[] { OrderStatus.Shipped, OrderStatus.Cancelled },
            OrderStatus.Shipped => new[] { OrderStatus.Delivered },
            _ => Array.Empty<OrderStatus>()
        };
    }

    private async Task<string?> RestoreInventoryAsync(
        Order order,
        CancellationToken cancellationToken)
    {
        if (order.OrderItems.Count == 0)
        {
            return "Inventory cannot be restored because this order has no item history.";
        }

        var productQuantities = order.OrderItems
            .GroupBy(item => item.ProductId)
            .Select(group => new
            {
                ProductId = group.Key,
                Quantity = group.Sum(item => (long)item.Quantity),
                HasInvalidQuantity = group.Any(item => item.Quantity <= 0)
            })
            .ToList();

        if (productQuantities.Any(item =>
                item.HasInvalidQuantity ||
                item.Quantity <= 0 ||
                item.Quantity > int.MaxValue))
        {
            return "Inventory cannot be restored because this order contains invalid item quantities.";
        }

        var productIds = productQuantities
            .Select(item => item.ProductId)
            .ToArray();
        var products = await _context.Products
            .Where(product => productIds.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id, cancellationToken);

        if (productIds.Any(productId => !products.ContainsKey(productId)))
        {
            return "Inventory cannot be restored because one or more purchased products no longer exist.";
        }

        foreach (var item in productQuantities)
        {
            var product = products[item.ProductId];
            var quantity = (int)item.Quantity;
            if (product.StockQuantity < 0 ||
                product.StockQuantity > int.MaxValue - quantity)
            {
                return "Inventory cannot be restored safely because a product stock quantity is invalid or too large.";
            }
        }

        foreach (var item in productQuantities)
        {
            products[item.ProductId].StockQuantity += (int)item.Quantity;
        }

        return null;
    }

    private static DateTimeOffset ToUtcDateTimeOffset(DateTime value)
    {
        return new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    }
}
