using Retail_Management.Models;

namespace Retail_Management.Interfaces
{
    public interface ICustomer
    {
        Task<IEnumerable<Customer>> GetCustomersWithRecentOrders(DateTime sinceDate);
        Task<Customer> GetCustomerWithHighestOrderCount();
        Task<Customer> GetCustomerWithMostSpentAmount();
    }
}