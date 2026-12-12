using EcommerceApp.Data;
using EcommerceApp.Models;
using EcommerceApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Controllers;

public class DashboardController : Controller
{
    private const int LowStockThreshold = 10;
    private const int RecentOrderLimit = 5;
    private const int InventoryAlertLimit = 8;
    private const int TopSellingProductLimit = 5;
    private const int MonthlySalesMonths = 6;

    private static readonly OrderStatus[] RecordedSalesStatuses =
        GetRecordedSalesStatuses();

    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var productStatistics = await _context.Products
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(products => new
            {
                TotalProducts = products.Count(),
                AvailableInventoryUnits = products
                    .Where(product => product.StockQuantity > 0)
                    .Sum(product => (long?)product.StockQuantity) ?? 0L,
                LowStockProductCount = products.Count(product =>
                    product.StockQuantity >= 1 &&
                    product.StockQuantity <= LowStockThreshold),
                OutOfStockProductCount = products.Count(product =>
                    product.StockQuantity <= 0)
            })
            .FirstOrDefaultAsync();

        var statusCounts = await _context.Orders
            .AsNoTracking()
            .GroupBy(order => order.Status)
            .Select(group => new
            {
                Status = group.Key,
                Count = group.Count()
            })
            .ToDictionaryAsync(result => result.Status, result => result.Count);

        var totalOrders = statusCounts.Values.Sum();
        var currentMonthStartUtc = GetCurrentMonthStartUtc();
        var nextMonthStartUtc = currentMonthStartUtc.AddMonths(1);
        var firstMonthStartUtc = currentMonthStartUtc.AddMonths(-(MonthlySalesMonths - 1));

        var qualifyingSalesOrders = _context.Orders
            .AsNoTracking()
            .Where(order => RecordedSalesStatuses.Contains(order.Status));

        var totalRecordedSales = await qualifyingSalesOrders
            .SumAsync(order => (decimal?)order.TotalAmount) ?? 0m;

        var averageQualifyingOrderValue = await qualifyingSalesOrders
            .AverageAsync(order => (decimal?)order.TotalAmount) ?? 0m;

        var currentMonthRecordedSales = await qualifyingSalesOrders
            .Where(order =>
                order.OrderDate >= currentMonthStartUtc &&
                order.OrderDate < nextMonthStartUtc)
            .SumAsync(order => (decimal?)order.TotalAmount) ?? 0m;

        var monthlySalesRows = await qualifyingSalesOrders
            .Where(order =>
                order.OrderDate >= firstMonthStartUtc &&
                order.OrderDate < nextMonthStartUtc)
            .GroupBy(order => new
            {
                order.OrderDate.Year,
                order.OrderDate.Month
            })
            .Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                RecordedSales = group.Sum(order => order.TotalAmount)
            })
            .OrderBy(result => result.Year)
            .ThenBy(result => result.Month)
            .ToListAsync();

        var monthlySalesByKey = monthlySalesRows.ToDictionary(
            result => (result.Year, result.Month),
            result => result.RecordedSales);

        var monthlySales = Enumerable.Range(0, MonthlySalesMonths)
            .Select(offset => firstMonthStartUtc.AddMonths(offset))
            .Select(month => new DashboardMonthlySalesViewModel
            {
                MonthLabel = month.ToString("MMM yyyy"),
                RecordedSales = monthlySalesByKey.TryGetValue(
                    (month.Year, month.Month),
                    out var sales)
                    ? sales
                    : 0m
            })
            .ToList();

        var maximumMonthlySales = monthlySales.Max(month => month.RecordedSales);
        foreach (var month in monthlySales)
        {
            month.BarWidthPercent = maximumMonthlySales > 0
                ? month.RecordedSales / maximumMonthlySales * 100m
                : 0m;
        }

        var orderStatusDistribution = Enum.GetValues<OrderStatus>()
            .Select(status =>
            {
                statusCounts.TryGetValue(status, out var count);
                return new DashboardOrderStatusViewModel
                {
                    Status = status,
                    OrderCount = count,
                    Percentage = totalOrders > 0
                        ? Math.Round(count * 100m / totalOrders, 1)
                        : 0m
                };
            })
            .ToList();

        var recentOrders = await _context.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.OrderDate)
            .ThenByDescending(order => order.Id)
            .Take(RecentOrderLimit)
            .Select(order => new DashboardRecentOrderViewModel
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status
            })
            .ToListAsync();

        var inventoryAlerts = await _context.Products
            .AsNoTracking()
            .Where(product => product.StockQuantity <= LowStockThreshold)
            .OrderBy(product => product.StockQuantity > 0)
            .ThenBy(product => product.StockQuantity)
            .ThenBy(product => product.Name)
            .Take(InventoryAlertLimit)
            .Select(product => new DashboardInventoryAlertViewModel
            {
                Id = product.Id,
                Name = product.Name,
                CategoryName = product.Category == null
                    ? "Uncategorized"
                    : product.Category.Name,
                StockQuantity = product.StockQuantity
            })
            .ToListAsync();

        var topSellingProducts = await _context.OrderItems
            .AsNoTracking()
            .Where(item =>
                item.Order != null &&
                RecordedSalesStatuses.Contains(item.Order.Status))
            .GroupBy(item => new
            {
                item.ProductId,
                ProductName = item.Product!.Name
            })
            .Select(group => new DashboardTopSellingProductViewModel
            {
                ProductName = group.Key.ProductName,
                UnitsSold = group.Sum(item => (long)item.Quantity),
                RecordedSales = group.Sum(item => item.UnitPrice * item.Quantity)
            })
            .OrderByDescending(product => product.UnitsSold)
            .ThenBy(product => product.ProductName)
            .Take(TopSellingProductLimit)
            .ToListAsync();

        var paidOrderCount = 0;
        if (Enum.TryParse<OrderStatus>("Paid", out var paidStatus) &&
            Enum.IsDefined(typeof(OrderStatus), paidStatus))
        {
            statusCounts.TryGetValue(paidStatus, out paidOrderCount);
        }

        return View(new DashboardViewModel
        {
            Products = new DashboardProductStatisticsViewModel
            {
                TotalProducts = productStatistics?.TotalProducts ?? 0,
                AvailableInventoryUnits = productStatistics?.AvailableInventoryUnits ?? 0L,
                LowStockProductCount = productStatistics?.LowStockProductCount ?? 0,
                OutOfStockProductCount = productStatistics?.OutOfStockProductCount ?? 0
            },
            Categories = new DashboardCategoryStatisticsViewModel
            {
                TotalCategories = await _context.Categories.CountAsync()
            },
            Orders = new DashboardOrderStatisticsViewModel
            {
                TotalOrders = totalOrders,
                PendingOrderCount = GetStatusCount(statusCounts, OrderStatus.Pending),
                PaidOrderCount = paidOrderCount,
                ShippedOrderCount = GetStatusCount(statusCounts, OrderStatus.Shipped),
                DeliveredOrderCount = GetStatusCount(statusCounts, OrderStatus.Delivered),
                CancelledOrderCount = GetStatusCount(statusCounts, OrderStatus.Cancelled)
            },
            Revenue = new DashboardRevenueStatisticsViewModel
            {
                TotalRecordedSales = totalRecordedSales,
                CurrentMonthRecordedSales = currentMonthRecordedSales,
                AverageQualifyingOrderValue = averageQualifyingOrderValue
            },
            AffectedInventoryProductCount =
                (productStatistics?.LowStockProductCount ?? 0) +
                (productStatistics?.OutOfStockProductCount ?? 0),
            RecentOrders = recentOrders,
            InventoryAlerts = inventoryAlerts,
            MonthlySales = monthlySales,
            OrderStatusDistribution = orderStatusDistribution,
            TopSellingProducts = topSellingProducts
        });
    }

    private static int GetStatusCount(
        IReadOnlyDictionary<OrderStatus, int> statusCounts,
        OrderStatus status)
    {
        return statusCounts.TryGetValue(status, out var count) ? count : 0;
    }

    private static DateTime GetCurrentMonthStartUtc()
    {
        var nowUtc = DateTime.UtcNow;
        return new DateTime(nowUtc.Year, nowUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
    }

    private static OrderStatus[] GetRecordedSalesStatuses()
    {
        var statuses = new List<OrderStatus>
        {
            OrderStatus.Shipped,
            OrderStatus.Delivered
        };

        if (Enum.TryParse<OrderStatus>("Paid", out var paidStatus) &&
            Enum.IsDefined(typeof(OrderStatus), paidStatus) &&
            !statuses.Contains(paidStatus))
        {
            statuses.Add(paidStatus);
        }

        return statuses.ToArray();
    }
}
