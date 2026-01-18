using SellPoint.Core.Entities;
using SellPoint.Core.Interfaces;
using SellPoint.Shared.DTOs;

namespace SellPoint.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<ProductBrowseDto>> BrowseProductsAsync(
            int? categoryId = null,
            int? vendorId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string? search = null,
            int page = 1,
            int pageSize = 20)
        {
            var query = await _productRepository.GetAllAsync();

            // Apply filters
            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (vendorId.HasValue)
                query = query.Where(p => p.VendorId == vendorId.Value);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Name.Contains(search) ||
                                        p.Description.Contains(search) ||
                                        p.SKU.Contains(search));

            // Apply pagination
            var products = query
                .OrderBy(p => p.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            return products.Select(p => new ProductBrowseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DiscountPrice = p.DiscountPrice,
                StockQuantity = p.StockQuantity,
                SKU = p.SKU,
                ImageUrl = p.ImageUrl,
                CategoryName = p.Category?.Name ?? "",
                VendorName = p.Vendor?.OwnerName ?? "",
                CategoryId = p.CategoryId
            });
        }

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return null;

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                DiscountPrice = product.DiscountPrice,
                StockQuantity = product.StockQuantity,
                SKU = product.SKU,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                VendorId = product.VendorId,
                IsFeatured = product.IsFeatured,
                CreatedAt = product.CreatedAt
            };
        }

        public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await _categoryRepository.GetActiveCategoriesAsync();
            return categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            });
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto dto, int vendorId)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                DiscountPrice = dto.DiscountPrice,
                StockQuantity = dto.StockQuantity,
                SKU = dto.SKU,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId,
                VendorId = vendorId,
                IsFeatured = dto.IsFeatured,
                ReorderLevel = dto.ReorderLevel
            };

            var createdProduct = await _productRepository.AddAsync(product);
            return await GetProductByIdAsync(createdProduct.Id);
        }

        public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto, int vendorId)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null || product.VendorId != vendorId)
                throw new UnauthorizedAccessException("Product not found or access denied");

            product.Name = dto.Name ?? product.Name;
            product.Description = dto.Description ?? product.Description;
            product.Price = dto.Price ?? product.Price;
            product.DiscountPrice = dto.DiscountPrice;
            product.StockQuantity = dto.StockQuantity ?? product.StockQuantity;
            product.SKU = dto.SKU ?? product.SKU;
            product.ImageUrl = dto.ImageUrl ?? product.ImageUrl;
            product.CategoryId = dto.CategoryId ?? product.CategoryId;
            product.IsFeatured = dto.IsFeatured ?? product.IsFeatured;
            product.ReorderLevel = dto.ReorderLevel ?? product.ReorderLevel;

            await _productRepository.UpdateAsync(product);
            return await GetProductByIdAsync(product.Id);
        }

        public async Task DeleteProductAsync(int id, int vendorId)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null || product.VendorId != vendorId)
                throw new UnauthorizedAccessException("Product not found or access denied");

            await _productRepository.DeleteAsync(product);
        }

        public async Task<IEnumerable<ProductBrowseDto>> GetProductsByVendorAsync(int vendorId)
        {
            var products = await _productRepository.GetProductsByVendorAsync(vendorId);
            return products.Select(p => new ProductBrowseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DiscountPrice = p.DiscountPrice,
                StockQuantity = p.StockQuantity,
                SKU = p.SKU,
                ImageUrl = p.ImageUrl,
                CategoryName = p.Category?.Name ?? "",
                VendorName = p.Vendor?.OwnerName ?? "",
                CategoryId = p.CategoryId
            });
        }

        public async Task<IEnumerable<ProductBrowseDto>> GetLowStockProductsAsync(int vendorId)
        {
            var products = await _productRepository.GetProductsWithLowStockAsync(10);
            var vendorProducts = products.Where(p => p.VendorId == vendorId);

            return vendorProducts.Select(p => new ProductBrowseDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DiscountPrice = p.DiscountPrice,
                StockQuantity = p.StockQuantity,
                SKU = p.SKU,
                ImageUrl = p.ImageUrl,
                CategoryName = p.Category?.Name ?? "",
                VendorName = p.Vendor?.OwnerName ?? "",
                CategoryId = p.CategoryId
            });
        }
    }
}