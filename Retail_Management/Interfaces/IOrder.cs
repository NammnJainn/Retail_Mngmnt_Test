using Retail_Management.Models;

namespace Retail_Management.Interfaces
{
    public interface IOrder
    {
        Task<IEnumerable<Order>> GetOrdersByCustomer(int customerId);
        Task<IEnumerable<Order>> GetOrdersInDateRange(DateTime startDate, DateTime endDate);
        Task<Order> GetOrderWithHighestTotalAmount();
    }
}