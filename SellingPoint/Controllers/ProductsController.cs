using Microsoft.AspNetCore.Mvc;
using SellPoint.Core.Interfaces;
using SellPoint.Shared.DTOs;

namespace SellingPoint.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("browse")]
        public async Task<IActionResult> BrowseProducts(
            [FromQuery] int? categoryId,
            [FromQuery] int? vendorId,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var products = await _productService.BrowseProductsAsync(
                categoryId, vendorId, minPrice, maxPrice, search, page, pageSize);

            return Ok(new
            {
                totalRecords = products.Count(),
                page,
                pageSize,
                products
            });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);

                if (product == null)
                    return NotFound("Product not found");

                return Ok(product);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var categories = await _productService.GetCategoriesAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

    }

}
