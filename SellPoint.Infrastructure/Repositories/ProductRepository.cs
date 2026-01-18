using SellPoint.Core.Entities;
using SellPoint.Core.Interfaces;
using SellPoint.Infrastructure.Data;

namespace SellPoint.Infrastructure.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await FindAsync(p => p.CategoryId == categoryId);
        }

        public async Task<IEnumerable<Product>> GetProductsByVendorAsync(int vendorId)
        {
            return await FindAsync(p => p.VendorId == vendorId);
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await FindAsync(p =>
                p.Name.Contains(searchTerm) ||
                p.Description.Contains(searchTerm) ||
                p.SKU.Contains(searchTerm));
        }

        public async Task<IEnumerable<Product>> GetFeaturedProductsAsync()
        {
            return await FindAsync(p => p.IsFeatured);
        }

        public async Task<IEnumerable<Product>> GetProductsWithLowStockAsync(int threshold)
        {
            return await FindAsync(p => p.StockQuantity <= p.ReorderLevel || p.StockQuantity <= threshold);
        }

        public async Task<bool> IsProductAvailableAsync(int productId, int quantity)
        {
            var product = await GetByIdAsync(productId);
            return product != null && product.StockQuantity >= quantity;
        }

        public async Task UpdateStockAsync(int productId, int quantity)
        {
            var product = await GetByIdAsync(productId);
            if (product != null)
            {
                product.StockQuantity = quantity;
                await UpdateAsync(product);
            }
        }
    }
}