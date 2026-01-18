using Microsoft.EntityFrameworkCore;
using SellPoint.Core.Entities;
using SellPoint.Core.Interfaces;
using SellPoint.Infrastructure.Data;

namespace SellPoint.Infrastructure.Repositories
{
    public class WishlistRepository : Repository<Wishlist>, IWishlistRepository
    {
        public WishlistRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Wishlist> GetWishlistItemAsync(string userId, int productId)
        {
            return await _context.Wishlists
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId && w.IsActive && !w.IsDeleted);
        }

        public async Task<IEnumerable<Wishlist>> GetUserWishlistAsync(string userId)
        {
            return await _context.Wishlists
                .Include(w => w.Product)
                .ThenInclude(p => p.Category)
                .Include(w => w.Product)
                .ThenInclude(p => p.Vendor)
                .Where(w => w.UserId == userId && w.IsActive && !w.IsDeleted && w.Product.IsActive && !w.Product.IsDeleted)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();
        }

        public async Task<bool> IsInWishlistAsync(string userId, int productId)
        {
            return await _context.Wishlists
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId && w.IsActive && !w.IsDeleted);
        }

        public async Task<int> GetWishlistCountAsync(string userId)
        {
            return await _context.Wishlists
                .CountAsync(w => w.UserId == userId && w.IsActive && !w.IsDeleted);
        }
    }
}