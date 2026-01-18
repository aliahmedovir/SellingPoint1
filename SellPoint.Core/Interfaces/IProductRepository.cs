using SellPoint.Core.Entities;

namespace SellPoint.Core.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> GetProductsByVendorAsync(int vendorId);
        Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
        Task<IEnumerable<Product>> GetFeaturedProductsAsync();
        Task<IEnumerable<Product>> GetProductsWithLowStockAsync(int threshold);
        Task<bool> IsProductAvailableAsync(int productId, int quantity);
        Task UpdateStockAsync(int productId, int quantity);
    }
}