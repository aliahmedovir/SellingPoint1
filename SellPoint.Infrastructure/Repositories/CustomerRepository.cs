using Microsoft.EntityFrameworkCore;
using SellPoint.Core.Entities;
using SellPoint.Core.Interfaces;
using SellPoint.Infrastructure.Data;

namespace SellPoint.Infrastructure.Repositories
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Customer> GetCustomerByUserIdAsync(string userId)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive && !c.IsDeleted);
        }

        public async Task<Customer> GetCustomerByEmailAsync(string email)
        {
            return await _context.Customers
                .FirstOrDefaultAsync(c => c.Email == email && c.IsActive && !c.IsDeleted);
        }

        public async Task<IEnumerable<Customer>> GetActiveCustomersAsync()
        {
            return await FindAsync(c => c.IsActive && !c.IsDeleted);
        }

        public async Task<decimal> GetTotalSpentByCustomerAsync(int customerId)
        {
            var customer = await GetByIdAsync(customerId);
            if (customer == null) return 0;

            return await _context.Orders
                .Where(o => o.CustomerId == customerId && o.IsActive && o.Status == Core.Enums.OrderStatus.Delivered)
                .SumAsync(o => o.TotalAmount);
        }

        public async Task<int> GetOrderCountByCustomerAsync(int customerId)
        {
            return await _context.Orders
                .CountAsync(o => o.CustomerId == customerId && o.IsActive);
        }
    }
}