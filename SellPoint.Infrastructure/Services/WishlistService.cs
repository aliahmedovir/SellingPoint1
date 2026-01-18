using SellPoint.Core.Entities;
using SellPoint.Core.Interfaces;
using SellPoint.Shared.DTOs;

namespace SellPoint.Infrastructure.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IWishlistRepository _wishlistRepository;

        public WishlistService(IWishlistRepository wishlistRepository)
        {
            _wishlistRepository = wishlistRepository;
        }

        public async Task<IEnumerable<WishlistDto>> GetUserWishlistAsync(string userId)
        {
            var wishlistItems = await _wishlistRepository.GetUserWishlistAsync(userId);

            return wishlistItems.Select(w => new WishlistDto
            {
                Id = w.Id,
                ProductId = w.ProductId,
                ProductName = w.Product.Name,
                ProductPrice = w.Product.Price,
                ProductDiscountPrice = w.Product.DiscountPrice,
                ProductImageUrl = w.Product.ImageUrl,
                CategoryName = w.Product.Category?.Name ?? "",
                VendorName = w.Product.Vendor?.OwnerName ?? "",
                AddedAt = w.AddedAt
            });
        }

        public async Task AddToWishlistAsync(string userId, AddToWishlistDto dto)
        {
            // Check if already in wishlist
            var existingItem = await _wishlistRepository.GetWishlistItemAsync(userId, dto.ProductId);
            if (existingItem != null)
                return; // Already in wishlist

            var wishlistItem = new Wishlist
            {
                UserId = userId,
                ProductId = dto.ProductId,
                AddedAt = DateTime.UtcNow
            };

            await _wishlistRepository.AddAsync(wishlistItem);
        }

        public async Task RemoveFromWishlistAsync(string userId, int productId)
        {
            var wishlistItem = await _wishlistRepository.GetWishlistItemAsync(userId, productId);
            if (wishlistItem != null)
            {
                await _wishlistRepository.DeleteAsync(wishlistItem);
            }
        }

        public async Task<bool> IsInWishlistAsync(string userId, int productId)
        {
            return await _wishlistRepository.IsInWishlistAsync(userId, productId);
        }

        public async Task<int> GetWishlistCountAsync(string userId)
        {
            return await _wishlistRepository.GetWishlistCountAsync(userId);
        }
    }
}