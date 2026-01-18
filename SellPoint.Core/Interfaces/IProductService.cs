using SellPoint.Shared.DTOs;

namespace SellPoint.Core.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductBrowseDto>> BrowseProductsAsync(
            int? categoryId = null,
            int? vendorId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string? search = null,
            int page = 1,
            int pageSize = 20);

        Task<ProductDto> GetProductByIdAsync(int id);
        Task<IEnumerable<CategoryDto>> GetCategoriesAsync();
        Task<ProductDto> CreateProductAsync(CreateProductDto dto, int vendorId);
        Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto, int vendorId);
        Task DeleteProductAsync(int id, int vendorId);
        Task<IEnumerable<ProductBrowseDto>> GetProductsByVendorAsync(int vendorId);
        Task<IEnumerable<ProductBrowseDto>> GetLowStockProductsAsync(int vendorId);
    }
}