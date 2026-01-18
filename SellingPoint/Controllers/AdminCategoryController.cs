using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellPoint.Core.Entities;
using SellPoint.Infrastructure.Data;
using SellPoint.Infrastructure.Entities;
using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

[Route("api/admin/categories")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminCategoryController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AdminCategoryController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/admin/categories
    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _context.Categories
            .Where(c => !c.IsDeleted)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.Description,
                c.IsActive,
                c.CreatedAt,
                c.CreatedBy,
                c.UpdatedAt,
                c.UpdatedBy
            })
            .ToListAsync();

        return Ok(categories);
    }

    // GET: api/admin/categories/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategory(int id)
    {
        var category = await _context.Categories
            .Where(c => c.Id == id && !c.IsDeleted)
            .FirstOrDefaultAsync();

        if (category == null)
            return NotFound("Category not found");

        return Ok(category);
    }

    // POST: api/admin/categories
    //[Route("admin/categories")]
    [HttpPost("create/{name}/{description?}")]
    public async Task<IActionResult> CreateCategory(string name, string description = "")
    {
        var category = new Category
        {
            Name = name,
            Description = description,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = User.Identity.Name ?? "Admin"
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return Ok(category);
    }

    // PUT: api/admin/categories/{id}
    [HttpPut("{id}/{name}/{description}/{isactive}")]
    public async Task<IActionResult> UpdateCategory(int id, string name, string description,bool isactive)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null || category.IsDeleted)
            return NotFound("Category not found");

        category.Name = name;
        category.Description = description;
        category.IsActive = isactive;
        category.UpdatedAt = DateTime.UtcNow;
        category.UpdatedBy = User.Identity.Name ?? "Admin";

        await _context.SaveChangesAsync();

        return Ok(category);
    }

    // DELETE: api/admin/categories/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null || category.IsDeleted)
            return NotFound("Category not found");

        // Soft delete
        category.IsDeleted = true;
        category.UpdatedAt = DateTime.UtcNow;
        category.UpdatedBy = User.Identity.Name ?? "Admin";

        await _context.SaveChangesAsync();

        return Ok("Category deleted successfully");
    }
}
