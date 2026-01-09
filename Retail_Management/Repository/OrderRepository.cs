using Retail_Management.Data;
using Retail_Management.Models;
using Retail_Management.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Retail_Management.Repositories
{
    public class OrderRepository : IOrder
    {
        private readonly RetailContext _context;

        public OrderRepository(RetailContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetOrdersByCustomer(int customerId)
        {
            return await _context.Orders.Where(o => o.CustomerId == customerId).ToListAsync();
        }
        public async Task<IEnumerable<Order>> GetOrdersInDateRange(DateTime startDate, DateTime endDate)
        {
            return await _context.Orders.Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate).ToListAsync();
        }
        public async Task<Order> GetOrderWithHighestTotalAmount()
        {
            return await _context.Orders
            .Select(o => new
            {
                Order = o,
                TotalAmount = o.OrderItems.Sum(oi => oi.Product.Price * oi.Quantity)
            })
            .OrderByDescending(x => x.TotalAmount)
            .Select(x => x.Order)
            .FirstOrDefaultAsync();

        }
    }
}