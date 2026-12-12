using System.Data.Common;
using EcommerceApp.Data;
using EcommerceApp.Models;
using EcommerceApp.Services;
using EcommerceApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Controllers;

public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        ApplicationDbContext context,
        IOrderService orderService,
        ILogger<OrdersController> logger)
    {
        _context = context;
        _orderService = orderService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        [FromQuery] OrderStatus? status,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid ||
            (status.HasValue && !Enum.IsDefined(typeof(OrderStatus), status.Value)))
        {
            return BadRequest();
        }

        IQueryable<Order> query = _context.Orders.AsNoTracking();
        if (status.HasValue)
        {
            query = query.Where(order => order.Status == status.Value);
        }

        var model = new OrderIndexViewModel
        {
            Orders = await query
                .OrderByDescending(order => order.OrderDate)
                .ThenByDescending(order => order.Id)
                .ToListAsync(cancellationToken),
            Status = status
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(item => item.OrderItems)
                .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (order is null)
        {
            return NotFound();
        }

        return View(new OrderDetailsViewModel
        {
            Order = order,
            AllowedNextStatuses = _orderService.GetAllowedNextStatuses(order.Status).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(
        [FromRoute] int id,
        [FromForm] OrderStatus? status,
        [FromForm] bool confirmCancellation = false,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        try
        {
            if (!ModelState.IsValid ||
                !status.HasValue ||
                !Enum.IsDefined(typeof(OrderStatus), status.Value))
            {
                TempData["Error"] = "Select a valid order status.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var result = await _orderService.UpdateStatusAsync(
                id,
                status.Value,
                confirmCancellation,
                cancellationToken);

            if (result.Failure == ServiceFailureKind.NotFound)
            {
                return NotFound();
            }

            if (!result.Succeeded)
            {
                TempData["Error"] = result.Errors.FirstOrDefault()?.Message
                    ?? "The order status could not be updated.";
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["Success"] = status.Value == OrderStatus.Cancelled
                ? $"Order #{id} was cancelled and its inventory was restored. No financial refund was issued."
                : $"Order #{id} was updated to {status.Value}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not update the status of order {OrderId}.", id);
            TempData["Error"] =
                "The order status could not be updated. No changes were saved; review the order and try again.";
        }
        catch (DbException exception)
        {
            _logger.LogError(exception, "A database error occurred while updating order {OrderId}.", id);
            TempData["Error"] =
                "The order status could not be updated because of a database conflict. No changes were saved; try again.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new OrderCreateViewModel();
        await FillProductLinesAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        OrderCreateViewModel model,
        CancellationToken cancellationToken)
    {
        NormalizeCustomerInformation(model);

        if (!ModelState.IsValid)
        {
            return await ReturnCreateViewAsync(model, cancellationToken);
        }

        try
        {
            var result = await _orderService.CreateAsync(
                new OrderCreateData(
                    model.CustomerName,
                    model.CustomerEmail,
                    model.ShippingAddress,
                    model.Lines.Select((line, index) => new OrderItemSelection(
                        line.ProductId,
                        line.Quantity,
                        index,
                        nameof(model.Lines))).ToList()),
                cancellationToken);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.Field, error.Message);
                }

                return await ReturnCreateViewAsync(model, cancellationToken);
            }

            TempData["Success"] = $"Order #{result.Value} was placed successfully.";
            return RedirectToAction(nameof(Details), new { id = result.Value });
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not save an order.");
            ModelState.AddModelError(
                string.Empty,
                "The order could not be saved. Inventory may have changed; review the current stock and try again.");
            return await ReturnCreateViewAsync(model, cancellationToken);
        }
        catch (DbException exception)
        {
            _logger.LogError(exception, "A database error occurred while placing an order.");
            ModelState.AddModelError(
                string.Empty,
                "The order could not be placed because inventory may have changed or the database was temporarily unavailable. Review the current stock and try again.");
            return await ReturnCreateViewAsync(model, cancellationToken);
        }
    }

    private void NormalizeCustomerInformation(OrderCreateViewModel model)
    {
        model.CustomerName = model.CustomerName?.Trim() ?? string.Empty;
        model.CustomerEmail = model.CustomerEmail?.Trim() ?? string.Empty;
        model.ShippingAddress = model.ShippingAddress?.Trim() ?? string.Empty;
    }

    private async Task<IActionResult> ReturnCreateViewAsync(
        OrderCreateViewModel model,
        CancellationToken cancellationToken)
    {
        await FillProductLinesAsync(model, cancellationToken);
        return View("Create", model);
    }

    private async Task FillProductLinesAsync(
        OrderCreateViewModel model,
        CancellationToken cancellationToken)
    {
        var submittedLines = model.Lines ?? new List<OrderLineViewModel>();
        var requestedQuantities = submittedLines
            .GroupBy(line => line.ProductId)
            .ToDictionary(group => group.Key, group => group.First().Quantity);

        var products = await _context.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .ToListAsync(cancellationToken);

        var productIndexes = products
            .Select((product, index) => new { product.Id, Index = index })
            .ToDictionary(item => item.Id, item => item.Index);
        model.Lines = products
            .Select(product => new OrderLineViewModel
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                AvailableStock = product.StockQuantity,
                Quantity = requestedQuantities.TryGetValue(product.Id, out var quantity)
                    ? quantity
                    : 0
            })
            .ToList();

        var lineEntries = ModelState
            .Where(entry => entry.Key.StartsWith("Lines[", StringComparison.Ordinal))
            .ToList();
        var lineErrors = new List<(string Key, string? Message)>();
        foreach (var entry in lineEntries)
        {
            if (entry.Value is null)
            {
                continue;
            }

            lineErrors.AddRange(entry.Value.Errors.Select(error =>
                (entry.Key, (string?)error.ErrorMessage)));
        }

        foreach (var entry in lineEntries)
        {
            ModelState.Remove(entry.Key);
        }

        foreach (var (key, message) in lineErrors)
        {
            var errorMessage = string.IsNullOrWhiteSpace(message)
                ? "Enter a valid product selection and quantity."
                : message;

            if (TryGetLineField(key, out var submittedIndex, out var fieldName) &&
                submittedIndex < submittedLines.Count &&
                productIndexes.TryGetValue(submittedLines[submittedIndex].ProductId, out var productIndex))
            {
                ModelState.AddModelError(
                    $"Lines[{productIndex}].{fieldName}",
                    errorMessage);
            }
            else
            {
                ModelState.AddModelError(string.Empty, errorMessage);
            }
        }
    }

    private static bool TryGetLineField(string key, out int index, out string fieldName)
    {
        index = 0;
        fieldName = string.Empty;

        const string prefix = "Lines[";
        if (!key.StartsWith(prefix, StringComparison.Ordinal))
        {
            return false;
        }

        var closingBracket = key.IndexOf(']', prefix.Length);
        if (closingBracket < 0 ||
            closingBracket + 1 >= key.Length ||
            key[closingBracket + 1] != '.' ||
            !int.TryParse(key.Substring(prefix.Length, closingBracket - prefix.Length), out index))
        {
            return false;
        }

        fieldName = key.Substring(closingBracket + 2);
        return fieldName.Length > 0;
    }
}
