

using SellPoint.Shared.DTOs;

namespace SellPoint.Core.Interfaces
{
    public interface IWishlistService
    {
        Task<IEnumerable<WishlistDto>> GetUserWishlistAsync(string userId);
        Task AddToWishlistAsync(string userId, AddToWishlistDto dto);
        Task RemoveFromWishlistAsync(string userId, int productId);
        Task<bool> IsInWishlistAsync(string userId, int productId);
        Task<int> GetWishlistCountAsync(string userId);
    }
}