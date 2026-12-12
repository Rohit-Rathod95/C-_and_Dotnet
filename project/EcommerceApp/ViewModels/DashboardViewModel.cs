using EcommerceApp.Models;

namespace EcommerceApp.ViewModels;

public class DashboardViewModel
{
    public DashboardProductStatisticsViewModel Products { get; set; } = new();

    public DashboardCategoryStatisticsViewModel Categories { get; set; } = new();

    public DashboardOrderStatisticsViewModel Orders { get; set; } = new();

    public DashboardRevenueStatisticsViewModel Revenue { get; set; } = new();

    public int AffectedInventoryProductCount { get; set; }

    public List<DashboardRecentOrderViewModel> RecentOrders { get; set; } = new();

    public List<DashboardInventoryAlertViewModel> InventoryAlerts { get; set; } = new();

    public List<DashboardMonthlySalesViewModel> MonthlySales { get; set; } = new();

    public List<DashboardOrderStatusViewModel> OrderStatusDistribution { get; set; } = new();

    public List<DashboardTopSellingProductViewModel> TopSellingProducts { get; set; } = new();
}

public class DashboardProductStatisticsViewModel
{
    public int TotalProducts { get; set; }

    public long AvailableInventoryUnits { get; set; }

    public int LowStockProductCount { get; set; }

    public int OutOfStockProductCount { get; set; }
}

public class DashboardCategoryStatisticsViewModel
{
    public int TotalCategories { get; set; }
}

public class DashboardOrderStatisticsViewModel
{
    public int TotalOrders { get; set; }

    public int PendingOrderCount { get; set; }

    public int PaidOrderCount { get; set; }

    public int ShippedOrderCount { get; set; }

    public int DeliveredOrderCount { get; set; }

    public int CancelledOrderCount { get; set; }
}

public class DashboardRevenueStatisticsViewModel
{
    public decimal TotalRecordedSales { get; set; }

    public decimal CurrentMonthRecordedSales { get; set; }

    public decimal AverageQualifyingOrderValue { get; set; }
}

public class DashboardRecentOrderViewModel
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public OrderStatus Status { get; set; }
}

public class DashboardInventoryAlertViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public int StockQuantity { get; set; }
}

public class DashboardMonthlySalesViewModel
{
    public string MonthLabel { get; set; } = string.Empty;

    public decimal RecordedSales { get; set; }

    public decimal BarWidthPercent { get; set; }
}

public class DashboardOrderStatusViewModel
{
    public OrderStatus Status { get; set; }

    public int OrderCount { get; set; }

    public decimal Percentage { get; set; }
}

public class DashboardTopSellingProductViewModel
{
    public string ProductName { get; set; } = string.Empty;

    public long UnitsSold { get; set; }

    public decimal RecordedSales { get; set; }
}
