using SellPoint.Shared.DTOs;

namespace SellPoint.Core.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderHistoryDto>> GetOrderHistoryAsync(string userId);
        Task<OrderTrackingDto> GetOrderStatusAsync(string userId, int orderId);
        Task<byte[]> DownloadInvoiceAsync(string userId, int orderId);
        Task<IEnumerable<VendorOrderDto>> GetVendorOrdersAsync(int vendorId);
        Task<VendorOrderDetailDto> GetVendorOrderDetailAsync(int vendorId, int orderId);
        Task UpdateOrderStatusAsync(int orderId, UpdateOrderStatusDto dto);
        Task<RevenueHistoryDto> GetVendorRevenueAsync(int vendorId, DateTime? startDate = null, DateTime? endDate = null);
    }
}