using SellPoint.Core.Entities;
using SellPoint.Shared.DTOs;

namespace SellPoint.Core.Interfaces
{
    public interface ICartService
    {
        Task<CartDto> GetCartAsync(string userId);
        Task AddToCartAsync(string userId, AddToCartDto dto);
        Task UpdateCartItemAsync(string userId, int productId, UpdateCartItemDto dto);
        Task RemoveFromCartAsync(string userId, int productId);
        Task ClearCartAsync(string userId);
        Task<OrderDto> CheckoutAsync(string userId, CheckoutDto dto);
    }
}