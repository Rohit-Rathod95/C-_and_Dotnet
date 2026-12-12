using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceApp.Models;
using EcommerceApp.Data;
using EcommerceApp.ViewModels;

namespace EcommerceApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    // Constructor
    public HomeController(
        ILogger<HomeController> logger,
        ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

public async Task<IActionResult> Index()
{
    var products = await _context.Products
        .AsNoTracking()
        .Include(p => p.Category)
        .ToListAsync();

    var categories = await _context.Categories
        .AsNoTracking()
        .ToListAsync();

    var viewModel = new StorefrontViewModel
    {
        Products = products,
        Categories = categories
    };

    return View(viewModel);
}

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> TestProducts()
    {
        var products = await _context.Products
            .AsNoTracking()
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.StockQuantity,
                p.ImageUrl,
                p.CategoryId,
                CategoryName = p.Category!.Name
            })
            .ToListAsync();

        return Json(products);
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id 
                        ?? HttpContext.TraceIdentifier
        });
    }
}