using EcommerceApp.DTOs.Categories;
using EcommerceApp.Models;
using EcommerceApp.Services;
using EcommerceApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Controllers;

public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetAllAsync(cancellationToken);
        return View(categories.Select(category => new CategoryListViewModel
            {
                Id = category.Id,
                Name = category.Name,
                ProductCount = category.ProductCount
            }).ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CategoryFormViewModel model,
        CancellationToken cancellationToken)
    {
        NormalizeForm(model);

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var result = await _categoryService.CreateAsync(
            new CategoryWriteData(model.Name),
            cancellationToken);
        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            return View("Form", model);
        }

        TempData["Success"] = $"Category \"{result.Value!.Name}\" was created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetForManagementAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        var model = new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name
        };

        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        [FromRoute] int id,
        CategoryFormViewModel model,
        CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        NormalizeForm(model);
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var result = await _categoryService.UpdateAsync(
            id,
            new CategoryWriteData(model.Name),
            cancellationToken);
        if (result.Failure == ServiceFailureKind.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            AddServiceErrors(result);
            return View("Form", model);
        }

        TempData["Success"] = $"Category \"{result.Value!.Name}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetSummaryAsync(id, cancellationToken);

        if (category is null)
        {
            return NotFound();
        }

        return View(new CategoryListViewModel
        {
            Id = category.Id,
            Name = category.Name,
            ProductCount = category.ProductCount
        });
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var result = await _categoryService.DeleteAsync(id, cancellationToken);
        if (result.Failure == ServiceFailureKind.NotFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            TempData["Error"] = result.Errors.FirstOrDefault()?.Message
                ?? "The category could not be deleted.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = $"Category \"{result.Value!.Name}\" was deleted.";
        return RedirectToAction(nameof(Index));
    }

    private void NormalizeForm(CategoryFormViewModel model)
    {
        model.Name = model.Name?.Trim() ?? string.Empty;
        if (model.Name.Length == 0)
        {
            ModelState.AddModelError(
                nameof(model.Name),
                "Category name cannot be empty or whitespace.");
        }
    }

    private void AddServiceErrors(ServiceOperationResult<CategoryResponseDto> result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(error.Field, error.Message);
        }
    }
}
