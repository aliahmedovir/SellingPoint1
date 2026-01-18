using SellPoint.Core.Entities;

namespace SellPoint.Core.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<bool> IsCategoryNameExistsAsync(string name, int? excludeId = null);
        Task<IEnumerable<Category>> GetActiveCategoriesAsync();
    }
}