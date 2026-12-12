using System.ComponentModel.DataAnnotations;
using EcommerceApp.Data;
using EcommerceApp.DTOs.Common;
using EcommerceApp.DTOs.Products;
using EcommerceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApp.Services;

public sealed class ProductService : IProductService
{
    private const decimal MaximumProductPrice = 9999999999999999.99m;

    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        ApplicationDbContext context,
        ILogger<ProductService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Product>> GetManagementProductsAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Product?> GetManagementProductAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
    }

    public async Task<PagedResponse<ProductResponseDto>> GetPageAsync(
        ProductListQueryDto request,
        CancellationToken cancellationToken)
    {
        IQueryable<Product> query = _context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(product =>
                product.Name.Contains(search) ||
                (product.Description != null && product.Description.Contains(search)) ||
                (product.Category != null && product.Category.Name.Contains(search)));
        }

        if (request.CategoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == request.CategoryId.Value);
        }

        if (request.MinPrice.HasValue)
        {
            query = query.Where(product => product.Price >= request.MinPrice.Value);
        }

        if (request.MaxPrice.HasValue)
        {
            query = query.Where(product => product.Price <= request.MaxPrice.Value);
        }

        if (request.InStock.HasValue)
        {
            query = request.InStock.Value
                ? query.Where(product => product.StockQuantity > 0)
                : query.Where(product => product.StockQuantity <= 0);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var descending = request.SortOrder.Equals("desc", StringComparison.OrdinalIgnoreCase);
        var orderedQuery = ApplySort(query, request.SortBy, descending);
        var items = await orderedQuery
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(product => new ProductResponseDto(
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                product.StockQuantity,
                product.ImageUrl,
                product.CategoryId,
                product.Category == null ? null : product.Category.Name))
            .ToListAsync(cancellationToken);

        return new PagedResponse<ProductResponseDto>(
            items,
            request.Page,
            request.PageSize,
            totalCount,
            totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)request.PageSize));
    }

    public Task<ProductResponseDto?> GetApiProductAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return _context.Products
            .AsNoTracking()
            .Where(product => product.Id == id)
            .Select(product => new ProductResponseDto(
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                product.StockQuantity,
                product.ImageUrl,
                product.CategoryId,
                product.Category == null ? null : product.Category.Name))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProductResponseDto>> GetCategoryProductsAsync(
        int categoryId,
        CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(product => product.CategoryId == categoryId)
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Select(product => new ProductResponseDto(
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                product.StockQuantity,
                product.ImageUrl,
                product.CategoryId,
                product.Category == null ? null : product.Category.Name))
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceOperationResult<Product>> CreateAsync(
        ProductWriteData data,
        CancellationToken cancellationToken)
    {
        var (normalizedData, errors) = await ValidateAsync(data, null, cancellationToken);
        if (errors.Count > 0)
        {
            return WriteFailure(errors);
        }

        var product = new Product
        {
            Name = normalizedData.Name!,
            Description = normalizedData.Description,
            Price = normalizedData.Price,
            StockQuantity = normalizedData.StockQuantity,
            ImageUrl = normalizedData.ImageUrl,
            CategoryId = normalizedData.CategoryId
        };

        _context.Products.Add(product);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return ServiceOperationResult<Product>.Success(product);
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not create product {ProductName}.", product.Name);
            return ServiceOperationResult<Product>.Conflict(
                "The product could not be saved because it conflicts with existing data.");
        }
    }

    public async Task<ServiceOperationResult<Product>> UpdateAsync(
        int id,
        ProductWriteData data,
        CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (product is null)
        {
            return ServiceOperationResult<Product>.NotFound();
        }

        var (normalizedData, errors) = await ValidateAsync(data, id, cancellationToken);
        if (errors.Count > 0)
        {
            return WriteFailure(errors);
        }

        product.Name = normalizedData.Name!;
        product.Description = normalizedData.Description;
        product.Price = normalizedData.Price;
        product.StockQuantity = normalizedData.StockQuantity;
        product.ImageUrl = normalizedData.ImageUrl;
        product.CategoryId = normalizedData.CategoryId;

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return ServiceOperationResult<Product>.Success(product);
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not update product {ProductId}.", id);
            return ServiceOperationResult<Product>.Conflict(
                "The product could not be saved because it conflicts with existing data.");
        }
    }

    public async Task<ServiceOperationResult<Product>> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (product is null)
        {
            return ServiceOperationResult<Product>.NotFound();
        }

        if (await _context.OrderItems.AnyAsync(
                item => item.ProductId == id,
                cancellationToken))
        {
            return ServiceOperationResult<Product>.Conflict(
                $"Product \"{product.Name}\" cannot be deleted because it appears in an order.");
        }

        _context.Products.Remove(product);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return ServiceOperationResult<Product>.Success(product);
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not delete product {ProductId}.", id);
            return ServiceOperationResult<Product>.Conflict(
                "The product could not be deleted because it is referenced by other records.");
        }
    }

    private async Task<(ProductWriteData Data, List<ServiceError> Errors)> ValidateAsync(
        ProductWriteData data,
        int? productIdToExclude,
        CancellationToken cancellationToken)
    {
        var name = data.Name?.Trim() ?? string.Empty;
        var imageUrl = string.IsNullOrWhiteSpace(data.ImageUrl)
            ? null
            : data.ImageUrl.Trim();
        var normalizedData = data with { Name = name, ImageUrl = imageUrl };
        var errors = new List<ServiceError>();

        if (name.Length == 0)
        {
            errors.Add(new ServiceError(nameof(data.Name), "Enter a product name."));
        }
        else if (name.Length > 150)
        {
            errors.Add(new ServiceError(nameof(data.Name), "The product name cannot exceed 150 characters."));
        }

        if (data.Price <= 0 ||
            data.Price > MaximumProductPrice ||
            data.Price != decimal.Round(data.Price, 2))
        {
            errors.Add(new ServiceError(
                nameof(data.Price),
                "Enter a price greater than zero with no more than two decimal places."));
        }

        if (data.StockQuantity < 0)
        {
            errors.Add(new ServiceError(nameof(data.StockQuantity), "Stock quantity cannot be negative."));
        }

        if (imageUrl is not null && !new UrlAttribute().IsValid(imageUrl))
        {
            errors.Add(new ServiceError(nameof(data.ImageUrl), "Enter a valid image URL."));
        }

        if (data.CategoryId <= 0 ||
            !await _context.Categories.AnyAsync(
                category => category.Id == data.CategoryId,
                cancellationToken))
        {
            errors.Add(new ServiceError(nameof(data.CategoryId), "The selected category does not exist."));
        }

        if (name.Length > 0)
        {
            var duplicateQuery = _context.Products
                .Where(product => product.Name == name);
            if (productIdToExclude.HasValue)
            {
                duplicateQuery = duplicateQuery
                    .Where(product => product.Id != productIdToExclude.Value);
            }

            if (await duplicateQuery.AnyAsync(cancellationToken))
            {
                errors.Add(new ServiceError(
                    nameof(data.Name),
                    "A product with this name already exists.",
                    IsConflict: true));
            }
        }

        return (normalizedData, errors);
    }

    private static ServiceOperationResult<Product> WriteFailure(List<ServiceError> errors)
    {
        return new ServiceOperationResult<Product>(
            errors.Any(error => error.IsConflict)
                ? ServiceFailureKind.Conflict
                : ServiceFailureKind.Validation,
            default,
            errors);
    }

    private static IOrderedQueryable<Product> ApplySort(
        IQueryable<Product> query,
        string sortBy,
        bool descending)
    {
        return (sortBy.ToLowerInvariant(), descending) switch
        {
            ("price", false) => query.OrderBy(product => product.Price).ThenBy(product => product.Id),
            ("price", true) => query.OrderByDescending(product => product.Price).ThenBy(product => product.Id),
            ("id", false) => query.OrderBy(product => product.Id),
            ("id", true) => query.OrderByDescending(product => product.Id),
            ("stock", false) => query.OrderBy(product => product.StockQuantity).ThenBy(product => product.Id),
            ("stock", true) => query.OrderByDescending(product => product.StockQuantity).ThenBy(product => product.Id),
            ("name", true) => query.OrderByDescending(product => product.Name).ThenBy(product => product.Id),
            _ => query.OrderBy(product => product.Name).ThenBy(product => product.Id)
        };
    }
}
