using Microsoft.EntityFrameworkCore;
using SellPoint.Core.Entities;
using SellPoint.Core.Interfaces;
using SellPoint.Infrastructure.Data;

namespace SellPoint.Infrastructure.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> IsCategoryNameExistsAsync(string name, int? excludeId = null)
        {
            var query = _dbSet.Where(c => c.Name.ToLower() == name.ToLower() && c.IsActive && !c.IsDeleted);
            if (excludeId.HasValue)
            {
                query = query.Where(c => c.Id != excludeId.Value);
            }
            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Category>> GetActiveCategoriesAsync()
        {
            return await FindAsync(c => c.IsActive && !c.IsDeleted);
        }
    }
}