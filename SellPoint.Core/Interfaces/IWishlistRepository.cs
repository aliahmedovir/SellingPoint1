using SellPoint.Core.Entities;

namespace SellPoint.Core.Interfaces
{
    public interface IWishlistRepository : IRepository<Wishlist>
    {
        Task<Wishlist> GetWishlistItemAsync(string userId, int productId);
        Task<IEnumerable<Wishlist>> GetUserWishlistAsync(string userId);
        Task<bool> IsInWishlistAsync(string userId, int productId);
        Task<int> GetWishlistCountAsync(string userId);
    }
}