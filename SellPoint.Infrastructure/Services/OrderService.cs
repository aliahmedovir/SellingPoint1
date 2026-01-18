using SellPoint.Core.Entities;
using SellPoint.Core.Enums;
using SellPoint.Core.Interfaces;
using SellPoint.Shared.DTOs;

namespace SellPoint.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IVendorRepository _vendorRepository;

        public OrderService(
            IOrderRepository orderRepository,
            ICustomerRepository customerRepository,
            IVendorRepository vendorRepository)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _vendorRepository = vendorRepository;
        }

        public async Task<IEnumerable<OrderHistoryDto>> GetOrderHistoryAsync(string userId)
        {
            var customer = await _customerRepository.GetCustomerByUserIdAsync(userId);
            if (customer == null) return new List<OrderHistoryDto>();

            var orders = await _orderRepository.GetOrdersByCustomerIdAsync(customer.Id);

            return orders.Select(o => new OrderHistoryDto
            {
                OrderId = o.Id,
                OrderNumber = o.OrderNumber,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                CreatedAt = o.CreatedAt,
                InvoiceNumber = o.Invoice?.InvoiceNumber,
                InvoiceDate = o.Invoice?.InvoiceDate,
                PdfPath = o.Invoice?.PdfPath
            });
        }

        public async Task<OrderTrackingDto> GetOrderStatusAsync(string userId, int orderId)
        {
            var customer = await _customerRepository.GetCustomerByUserIdAsync(userId);
            if (customer == null) return null;

            var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);
            if (order == null || order.CustomerId != customer.Id) return null;

            return new OrderTrackingDto
            {
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                DeliveredAt = order.DeliveredAt
            };
        }

        public async Task<byte[]> DownloadInvoiceAsync(string userId, int orderId)
        {
            var customer = await _customerRepository.GetCustomerByUserIdAsync(userId);
            if (customer == null) return null;

            var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);
            if (order == null || order.CustomerId != customer.Id || order.Invoice == null) return null;

            // In a real implementation, you'd generate or retrieve the PDF here
            // For now, return null as placeholder
            return null;
        }

        public async Task<IEnumerable<VendorOrderDto>> GetVendorOrdersAsync(int vendorId)
        {
            var orders = await _orderRepository.GetOrdersByVendorIdAsync(vendorId);

            return orders.Select(o => new VendorOrderDto
            {
                OrderId = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerName = o.Customer?.FullName ?? "",
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                CreatedAt = o.CreatedAt,
                ItemCount = o.OrderItems.Count
            });
        }

        public async Task<VendorOrderDetailDto> GetVendorOrderDetailAsync(int vendorId, int orderId)
        {
            var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);
            if (order == null) return null;

            var vendorItems = order.OrderItems.Where(oi => oi.Product.VendorId == vendorId).ToList();

            return new VendorOrderDetailDto
            {
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerName = order.Customer?.FullName ?? "",
                CustomerEmail = order.Customer?.Email ?? "",
                ShippingAddress = order.ShippingAddress,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                Items = vendorItems.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    TotalPrice = oi.TotalPrice
                }).ToList(),
                Subtotal = vendorItems.Sum(oi => oi.TotalPrice)
            };
        }

        public async Task UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto)
        {
            await _orderRepository.UpdateOrderStatusAsync(orderId, Enum.Parse<OrderStatus>(dto.Status));
        }

        public async Task<RevenueHistoryDto> GetVendorRevenueAsync(int vendorId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var vendor = await _vendorRepository.GetByIdAsync(vendorId);
            if (vendor == null) return null;

            var totalRevenue = await _vendorRepository.GetTotalRevenueByVendorAsync(vendorId);
            var monthlyRevenue = await _orderRepository.GetTotalRevenueAsync(
                startDate ?? DateTime.UtcNow.AddMonths(-1),
                endDate ?? DateTime.UtcNow);

            return new RevenueHistoryDto
            {
                TotalRevenue = totalRevenue,
                MonthlyRevenue = monthlyRevenue,
                Period = startDate.HasValue && endDate.HasValue
                    ? $"{startDate.Value:MMM dd} - {endDate.Value:MMM dd, yyyy}"
                    : "Last 30 days"
            };
        }
    }
}