using SellPoint.Core.Entities;

namespace SellPoint.Core.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<Customer> GetCustomerByUserIdAsync(string userId);
        Task<Customer> GetCustomerByEmailAsync(string email);
        Task<IEnumerable<Customer>> GetActiveCustomersAsync();
        Task<decimal> GetTotalSpentByCustomerAsync(int customerId);
        Task<int> GetOrderCountByCustomerAsync(int customerId);
    }
}