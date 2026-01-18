using Microsoft.EntityFrameworkCore;
using SellPoint.Core.Entities;
using SellPoint.Core.Interfaces;
using SellPoint.Infrastructure.Data;

namespace SellPoint.Infrastructure.Repositories
{
    public class VendorRepository : Repository<Vendor>, IVendorRepository
    {
        public VendorRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Vendor> GetVendorByUserIdAsync(string userId)
        {
            return await _context.Vendors
                .FirstOrDefaultAsync(v => v.UserId == userId && v.IsActive && !v.IsDeleted);
        }

        public async Task<Vendor> GetVendorByEmailAsync(string email)
        {
            return await _context.Vendors
                .FirstOrDefaultAsync(v => v.ContactEmail == email && v.IsActive && !v.IsDeleted);
        }

        public async Task<IEnumerable<Vendor>> GetPendingVendorsAsync()
        {
            return await FindAsync(v => !v.IsApproved);
        }

        public async Task<IEnumerable<Vendor>> GetApprovedVendorsAsync()
        {
            return await FindAsync(v => v.IsApproved && v.IsActive && !v.IsDeleted);
        }

        public async Task<decimal> GetTotalRevenueByVendorAsync(int vendorId)
        {
            return await _context.OrderItems
                .Where(oi => oi.Product.VendorId == vendorId)
                .Join(_context.Orders,
                    oi => oi.OrderId,
                    o => o.Id,
                    (oi, o) => new { oi, o })
                .Where(x => x.o.IsActive && x.o.Status == Core.Enums.OrderStatus.Delivered)
                .SumAsync(x => x.oi.TotalPrice);
        }

        public async Task<int> GetProductCountByVendorAsync(int vendorId)
        {
            return await _context.Products
                .CountAsync(p => p.VendorId == vendorId && p.IsActive && !p.IsDeleted);
        }

        public async Task ApproveVendorAsync(int vendorId)
        {
            var vendor = await GetByIdAsync(vendorId);
            if (vendor != null)
            {
                vendor.IsApproved = true;
                await UpdateAsync(vendor);
            }
        }

        public async Task SuspendVendorAsync(int vendorId)
        {
            var vendor = await GetByIdAsync(vendorId);
            if (vendor != null)
            {
                vendor.IsSuspended = true;
                await UpdateAsync(vendor);
            }
        }
    }
}