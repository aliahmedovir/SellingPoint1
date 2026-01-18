using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellPoint.Core.Entities;
using SellPoint.Infrastructure.Data;
using SellPoint.Infrastructure.Entities;
using SellPoint.Shared.DTOs;

namespace SellingPoint.Controllers
{
    [Route("api/vendor/products")]
    [ApiController]
    [Authorize(Roles = "Vendor")]
    public class VendorProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public VendorProductController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<string> GetVendorId()
        {
            var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                    ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var user = await _userManager.FindByIdAsync(userId);
            return user.Id;
        }


        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var vendorId = await GetVendorId();
            var vendor = await _context.Vendors.FirstOrDefaultAsync(x => x.UserId == vendorId);
            if (vendor == null) return NotFound("Vendor not found");

            var products = await _context.Products
                .Where(p => p.VendorId == vendor.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.DiscountPrice,
                    p.StockQuantity,
                    p.SKU,
                    p.CategoryId,
                    p.ImageUrl,
                    p.IsActive,
                    p.CreatedAt,
                    p.UpdatedAt
                })
                .ToListAsync();

            return Ok(products);
        }
        [HttpGet("cate")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .Select(c => new
                {
                    c.Id,
                    c.Name
                })
                .ToListAsync();

            return Ok(categories);
        }
        [HttpPost("add")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddProduct([FromForm] ProductDto model)
        {
            var vendorId = await GetVendorId();
            var vendorpk = _context.Vendors.FirstOrDefault(x=>x.UserId==vendorId);

            string? imagePath = null;

            if (model.Image != null)
            {
                var folderPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "product-images"
                );

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.Image.FileName)}";
                var fullPath = Path.Combine(folderPath, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                await model.Image.CopyToAsync(stream);

                imagePath = $"/product-images/{fileName}";

            }
            var product = new Product
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                DiscountPrice = model.DiscountPrice,
                StockQuantity = model.StockQuantity,
                SKU = model.SKU,
                CategoryId = model.CategoryId,
                ImageUrl = imagePath,
                VendorId = vendorpk.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [HttpPut("update/{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] ProductDto model)
        {
            var vendorId = await GetVendorId();
            var vendorpk = _context.Vendors.FirstOrDefault(x => x.UserId == vendorId);
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.VendorId == vendorpk.Id);
            if (product == null) return NotFound();                      
                   
            if (model.Image != null)
            {
                // ❌ delete old image
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    var oldImagePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        product.ImageUrl.TrimStart('/')
                    );

                    if (System.IO.File.Exists(oldImagePath))
                        System.IO.File.Delete(oldImagePath);
                }

                // ✅ save new image
                var folderPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "product-images"
                );

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.Image.FileName)}";
                var newImagePath = Path.Combine(folderPath, fileName);

                using var stream = new FileStream(newImagePath, FileMode.Create);
                await model.Image.CopyToAsync(stream);

                product.ImageUrl = $"/product-images/{fileName}";
            }


            product.Name = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;
            product.DiscountPrice = model.DiscountPrice;
            product.StockQuantity = model.StockQuantity;
            product.CategoryId = model.CategoryId;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var vendorId = await GetVendorId();
            var vendorpk = _context.Vendors.FirstOrDefault(x => x.UserId == vendorId);
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id && p.VendorId == vendorpk.Id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return Ok("Product deleted");
        }
    }



}
