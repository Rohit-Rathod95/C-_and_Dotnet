using EcommerceApp.DTOs.Common;
using EcommerceApp.DTOs.Orders;
using EcommerceApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers.Api;

/// <summary>Provides REST endpoints for order retrieval and lifecycle actions.</summary>
[ApiController]
[Route("api/orders")]
public sealed class OrdersApiController : ApiControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersApiController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>Lists orders using optional status, customer, date, and pagination filters.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<OrderSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<PagedResponse<OrderSummaryDto>>> GetAll(
        [FromQuery] OrderListQueryDto query,
        CancellationToken cancellationToken)
    {
        return Ok(await _orderService.GetPageAsync(query, cancellationToken));
    }

    /// <summary>Returns an order and its historical line-item prices.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<OrderDetailsDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return CreateProblem(StatusCodes.Status400BadRequest, "Bad Request", "Order ID must be positive.");
        }

        var order = await _orderService.GetDetailsAsync(id, cancellationToken);
        return order is null
            ? CreateProblem(StatusCodes.Status404NotFound, "Not Found", "The requested order was not found.")
            : Ok(order);
    }

    /// <summary>Creates an order using current server-side prices and available inventory.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDetailsDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<ActionResult<OrderDetailsDto>> Create(
        CreateOrderDto request,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.CreateAsync(
            new OrderCreateData(
                request.CustomerName,
                request.CustomerEmail,
                request.ShippingAddress,
                request.Items
                    .Select((item, index) => new OrderItemSelection(
                        item.ProductId,
                        item.Quantity,
                        index,
                        nameof(request.Items)))
                    .ToList()),
            cancellationToken);

        if (!result.Succeeded)
        {
            return ToFailure(result);
        }

        var order = await _orderService.GetDetailsAsync(result.Value, cancellationToken);
        if (order is null)
        {
            return CreateProblem(
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "The order was created but could not be retrieved.");
        }

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    /// <summary>Requests an allowed lifecycle transition, optionally confirming cancellation.</summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateOrderStatusDto request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return CreateProblem(StatusCodes.Status400BadRequest, "Bad Request", "Order ID must be positive.");
        }

        if (!request.Status.HasValue)
        {
            return CreateValidationProblem(nameof(request.Status), "Select an order status.");
        }

        var result = await _orderService.UpdateStatusAsync(
            id,
            request.Status.Value,
            request.ConfirmCancellation,
            cancellationToken);

        return result.Succeeded ? NoContent() : ToFailure(result);
    }
}
