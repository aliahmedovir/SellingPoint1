using SellPoint.Core.Entities;
using SellPoint.Core.Interfaces;
using SellPoint.Shared.DTOs;

namespace SellPoint.Infrastructure.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;

        public CartService(
            ICartRepository cartRepository,
            IProductRepository productRepository,
            ICustomerRepository customerRepository,
            IOrderRepository orderRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
        }

        public async Task<CartDto> GetCartAsync(string userId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            var customer = await _customerRepository.GetCustomerByUserIdAsync(userId);

            if (cart == null || !cart.Items.Any())
            {
                return new CartDto
                {
                    Items = new List<CartItemDto>(),
                    CustomerFullName = customer?.FullName ?? "",
                    CustomerEmail = customer?.Email ?? "",
                    CustomerPhone = customer?.PhoneNumber ?? ""
                };
            }

            return new CartDto
            {
                CartId = cart.Id,
                Items = cart.Items.Select(i => new CartItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Price = i.Product.Price,
                    Quantity = i.Quantity,
                    ImageUrl = i.Product.ImageUrl
                }).ToList(),
                CustomerFullName = customer?.FullName ?? "",
                CustomerEmail = customer?.Email ?? "",
                CustomerPhone = customer?.PhoneNumber ?? ""
            };
        }

        public async Task AddToCartAsync(string userId, AddToCartDto dto)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                await _cartRepository.AddAsync(cart);
            }

            var existingItem = await _cartRepository.GetCartItemAsync(cart.Id, dto.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
                await _cartRepository.UpdateCartItemQuantityAsync(existingItem, existingItem.Quantity);
            }
            else
            {
                var cartItem = new CartItem
                {
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                };
                await _cartRepository.AddItemToCartAsync(cart, cartItem);
            }
        }

        public async Task UpdateCartItemAsync(string userId, int productId, UpdateCartItemDto dto)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null) return;

            var cartItem = await _cartRepository.GetCartItemAsync(cart.Id, productId);
            if (cartItem == null) return;

            if (dto.Quantity <= 0)
            {
                await _cartRepository.RemoveItemFromCartAsync(cartItem);
            }
            else
            {
                await _cartRepository.UpdateCartItemQuantityAsync(cartItem, dto.Quantity);
            }
        }

        public async Task RemoveFromCartAsync(string userId, int productId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null) return;

            var cartItem = await _cartRepository.GetCartItemAsync(cart.Id, productId);
            if (cartItem != null)
            {
                await _cartRepository.RemoveItemFromCartAsync(cartItem);
            }
        }

        public async Task ClearCartAsync(string userId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart != null)
            {
                await _cartRepository.ClearCartAsync(cart);
            }
        }

        public async Task<OrderDto> CheckoutAsync(string userId, CheckoutDto dto)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null || !cart.Items.Any())
                throw new InvalidOperationException("Cart is empty");

            var customer = await _customerRepository.GetCustomerByUserIdAsync(userId);
            if (customer == null)
                throw new InvalidOperationException("Customer not found");

            var order = new Order
            {
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}",
                CustomerId = customer.Id,
                ShippingAddress = dto.ShippingAddress,
                SubTotal = cart.Items.Sum(i => i.Product.Price * i.Quantity),
                TaxAmount = 0,
                ShippingCharges = 0,
                TotalAmount = cart.Items.Sum(i => i.Product.Price * i.Quantity),
                Status = Core.Enums.OrderStatus.Pending,
                OrderItems = cart.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.Product.Price,
                    TotalPrice = i.Product.Price * i.Quantity
                }).ToList()
            };

            var createdOrder = await _orderRepository.AddAsync(order);

            // Clear the cart
            cart.IsActive = false;
            await _cartRepository.UpdateAsync(cart);

            return new OrderDto
            {
                Id = createdOrder.Id,
                OrderNumber = createdOrder.OrderNumber,
                TotalAmount = createdOrder.TotalAmount,
                Status = createdOrder.Status.ToString(),
                CreatedAt = createdOrder.CreatedAt
            };
        }
    }
}