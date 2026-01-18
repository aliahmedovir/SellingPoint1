using SellPoint.Core.Entities;

namespace SellPoint.Core.Interfaces
{
    public interface IVendorRepository : IRepository<Vendor>
    {
        Task<Vendor> GetVendorByUserIdAsync(string userId);
        Task<Vendor> GetVendorByEmailAsync(string email);
        Task<IEnumerable<Vendor>> GetPendingVendorsAsync();
        Task<IEnumerable<Vendor>> GetApprovedVendorsAsync();
        Task<decimal> GetTotalRevenueByVendorAsync(int vendorId);
        Task<int> GetProductCountByVendorAsync(int vendorId);
        Task ApproveVendorAsync(int vendorId);
        Task SuspendVendorAsync(int vendorId);
    }
}