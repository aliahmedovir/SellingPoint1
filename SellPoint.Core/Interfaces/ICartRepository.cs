using SellPoint.Core.Entities;

namespace SellPoint.Core.Interfaces
{
    public interface ICartRepository : IRepository<Cart>
    {
        Task<Cart> GetCartByUserIdAsync(string userId);
        Task<CartItem> GetCartItemAsync(int cartId, int productId);
        Task AddItemToCartAsync(Cart cart, CartItem item);
        Task UpdateCartItemQuantityAsync(CartItem item, int quantity);
        Task RemoveItemFromCartAsync(CartItem item);
        Task ClearCartAsync(Cart cart);
        Task<int> GetCartItemCountAsync(string userId);
        Task<decimal> GetCartTotalAsync(string userId);
    }
}