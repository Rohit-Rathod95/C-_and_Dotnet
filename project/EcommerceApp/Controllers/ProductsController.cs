using EcommerceApp.DTOs.Categories;
using EcommerceApp.Models;
using EcommerceApp.Services;
using EcommerceApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceApp.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductsController(
        IProductService productService,
        ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var products = await _productService.GetManagementProductsAsync(cancellationToken);
        return View(products.ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await LoadCategoriesAsync(null, cancellationToken);
        return View("Form", new ProductFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ProductFormViewModel model,
        CancellationToken cancellationToken)
    {
        NormalizeForm(model);

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId, cancellationToken);
            return View("Form", model);
        }

        var result = await _productService.CreateAsync(ToWriteData(model), cancellationToken);
        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            await LoadCategoriesAsync(model.CategoryId, cancellationToken);
            return View("Form", model);
        }

        TempData["Success"] = $"Product \"{result.Value!.Name}\" was created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var product = await _productService.GetManagementProductAsync(id, cancellationToken);
        if (product is null)
        {
            return NotFound();
        }

        var model = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            ImageUrl = product.ImageUrl,
            CategoryId = product.CategoryId
        };

        await LoadCategoriesAsync(model.CategoryId, cancellationToken);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        ProductFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        NormalizeForm(model);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId, cancellationToken);
            return View("Form", model);
        }

        var result = await _productService.UpdateAsync(id, ToWriteData(model), cancellationToken);
        if (result.Failure == ServiceFailureKind.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            await LoadCategoriesAsync(model.CategoryId, cancellationToken);
            return View("Form", model);
        }

        TempData["Success"] = $"Product \"{result.Value!.Name}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var product = await _productService.GetManagementProductAsync(id, cancellationToken);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var result = await _productService.DeleteAsync(id, cancellationToken);
        if (result.Failure == ServiceFailureKind.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            TempData["Error"] = result.Errors.FirstOrDefault()?.Message
                ?? "The product could not be deleted.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = $"Product \"{result.Value!.Name}\" was deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(
        int? selectedCategoryId,
        CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetAllAsync(cancellationToken);

        ViewBag.Categories = new SelectList(
            categories,
            nameof(CategoryResponseDto.Id),
            nameof(CategoryResponseDto.Name),
            selectedCategoryId);
    }

    private void NormalizeForm(ProductFormViewModel model)
    {
        model.Name = model.Name?.Trim() ?? string.Empty;
        model.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl)
            ? null
            : model.ImageUrl.Trim();
    }

    private static ProductWriteData ToWriteData(ProductFormViewModel model)
    {
        return new ProductWriteData(
            model.Name,
            model.Description,
            model.Price,
            model.StockQuantity,
            model.ImageUrl,
            model.CategoryId);
    }

    private void AddServiceErrors(ServiceOperationResult<Product> result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(error.Field, error.Message);
        }
    }
}
