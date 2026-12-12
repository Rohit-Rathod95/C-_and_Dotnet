using EcommerceApp.DTOs.Common;
using EcommerceApp.DTOs.Orders;
using EcommerceApp.Models;

namespace EcommerceApp.Services;

public interface IOrderService
{
    Task<PagedResponse<OrderSummaryDto>> GetPageAsync(
        OrderListQueryDto query,
        CancellationToken cancellationToken);

    Task<OrderDetailsDto?> GetDetailsAsync(
        int id,
        CancellationToken cancellationToken);

    Task<ServiceOperationResult<int>> CreateAsync(
        OrderCreateData data,
        CancellationToken cancellationToken);

    Task<ServiceOperationResult<int>> UpdateStatusAsync(
        int id,
        OrderStatus requestedStatus,
        bool confirmCancellation,
        CancellationToken cancellationToken);

    IReadOnlyList<OrderStatus> GetAllowedNextStatuses(OrderStatus currentStatus);
}
