using EcommerceApp.DTOs.Categories;
using EcommerceApp.Models;

namespace EcommerceApp.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryResponseDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<CategoryResponseDto?> GetSummaryAsync(int id, CancellationToken cancellationToken);

    Task<Category?> GetForManagementAsync(int id, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

    Task<ServiceOperationResult<CategoryResponseDto>> CreateAsync(
        CategoryWriteData data,
        CancellationToken cancellationToken);

    Task<ServiceOperationResult<CategoryResponseDto>> UpdateAsync(
        int id,
        CategoryWriteData data,
        CancellationToken cancellationToken);

    Task<ServiceOperationResult<CategoryResponseDto>> DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}
