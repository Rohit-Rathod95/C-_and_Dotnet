using EcommerceApp.DTOs.Common;
using EcommerceApp.DTOs.Products;
using EcommerceApp.Models;

namespace EcommerceApp.Services;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetManagementProductsAsync(CancellationToken cancellationToken);

    Task<Product?> GetManagementProductAsync(int id, CancellationToken cancellationToken);

    Task<PagedResponse<ProductResponseDto>> GetPageAsync(
        ProductListQueryDto query,
        CancellationToken cancellationToken);

    Task<ProductResponseDto?> GetApiProductAsync(int id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductResponseDto>> GetCategoryProductsAsync(
        int categoryId,
        CancellationToken cancellationToken);

    Task<ServiceOperationResult<Product>> CreateAsync(
        ProductWriteData data,
        CancellationToken cancellationToken);

    Task<ServiceOperationResult<Product>> UpdateAsync(
        int id,
        ProductWriteData data,
        CancellationToken cancellationToken);

    Task<ServiceOperationResult<Product>> DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}
