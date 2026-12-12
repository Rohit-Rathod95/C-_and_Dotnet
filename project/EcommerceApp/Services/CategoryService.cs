using EcommerceApp.Data;
using EcommerceApp.DTOs.Categories;
using EcommerceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Services;

public sealed class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(
        ApplicationDbContext context,
        ILogger<CategoryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IReadOnlyList<CategoryResponseDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .Select(category => new CategoryResponseDto(
                category.Id,
                category.Name,
                category.Products.Count()))
            .ToListAsync(cancellationToken);
    }

    public Task<CategoryResponseDto?> GetSummaryAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return _context.Categories
            .AsNoTracking()
            .Where(category => category.Id == id)
            .Select(category => new CategoryResponseDto(
                category.Id,
                category.Name,
                category.Products.Count()))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<Category?> GetForManagementAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(category => category.Id == id, cancellationToken);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
    {
        return _context.Categories
            .AnyAsync(category => category.Id == id, cancellationToken);
    }

    public async Task<ServiceOperationResult<CategoryResponseDto>> CreateAsync(
        CategoryWriteData data,
        CancellationToken cancellationToken)
    {
        var (name, errors) = await ValidateNameAsync(data.Name, null, cancellationToken);
        if (errors.Count > 0)
        {
            return WriteFailure(errors);
        }

        var category = new Category { Name = name };
        _context.Categories.Add(category);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return ServiceOperationResult<CategoryResponseDto>.Success(
                new CategoryResponseDto(category.Id, category.Name, 0));
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not create category {CategoryName}.", name);
            return ServiceOperationResult<CategoryResponseDto>.Conflict(
                "The category could not be saved because it conflicts with existing data.");
        }
    }

    public async Task<ServiceOperationResult<CategoryResponseDto>> UpdateAsync(
        int id,
        CategoryWriteData data,
        CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (category is null)
        {
            return ServiceOperationResult<CategoryResponseDto>.NotFound();
        }

        var (name, errors) = await ValidateNameAsync(data.Name, id, cancellationToken);
        if (errors.Count > 0)
        {
            return WriteFailure(errors);
        }

        category.Name = name;
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return ServiceOperationResult<CategoryResponseDto>.Success(
                new CategoryResponseDto(category.Id, category.Name, 0));
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not update category {CategoryId}.", id);
            return ServiceOperationResult<CategoryResponseDto>.Conflict(
                "The category could not be saved because it conflicts with existing data.");
        }
    }

    public async Task<ServiceOperationResult<CategoryResponseDto>> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (category is null)
        {
            return ServiceOperationResult<CategoryResponseDto>.NotFound();
        }

        if (await _context.Products.AnyAsync(
                product => product.CategoryId == id,
                cancellationToken))
        {
            return ServiceOperationResult<CategoryResponseDto>.Conflict(
                $"Category \"{category.Name}\" cannot be deleted while it contains products. Reassign or remove those products first.");
        }

        _context.Categories.Remove(category);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return ServiceOperationResult<CategoryResponseDto>.Success(
                new CategoryResponseDto(category.Id, category.Name, 0));
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not delete category {CategoryId}.", id);
            return ServiceOperationResult<CategoryResponseDto>.Conflict(
                "The category could not be deleted because it is still referenced by other records.");
        }
    }

    private async Task<(string Name, List<ServiceError> Errors)> ValidateNameAsync(
        string? submittedName,
        int? categoryIdToExclude,
        CancellationToken cancellationToken)
    {
        var name = submittedName?.Trim() ?? string.Empty;
        var errors = new List<ServiceError>();

        if (name.Length == 0)
        {
            errors.Add(new ServiceError(nameof(CategoryWriteData.Name), "Category name cannot be empty or whitespace."));
        }
        else if (name.Length > 100)
        {
            errors.Add(new ServiceError(nameof(CategoryWriteData.Name), "The category name cannot exceed 100 characters."));
        }

        if (name.Length > 0)
        {
            var normalizedName = name.ToUpperInvariant();
            var duplicateQuery = _context.Categories
                .Where(category => category.Name.ToUpper() == normalizedName);

            if (categoryIdToExclude.HasValue)
            {
                duplicateQuery = duplicateQuery
                    .Where(category => category.Id != categoryIdToExclude.Value);
            }

            if (await duplicateQuery.AnyAsync(cancellationToken))
            {
                errors.Add(new ServiceError(
                    nameof(CategoryWriteData.Name),
                    "A category with this name already exists.",
                    IsConflict: true));
            }
        }

        return (name, errors);
    }

    private static ServiceOperationResult<CategoryResponseDto> WriteFailure(
        List<ServiceError> errors)
    {
        return new ServiceOperationResult<CategoryResponseDto>(
            errors.Any(error => error.IsConflict)
                ? ServiceFailureKind.Conflict
                : ServiceFailureKind.Validation,
            default,
            errors);
    }
}
