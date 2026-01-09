using Retail_Management.Data;
using Retail_Management.Models;
using Retail_Management.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Retail_Management.Repositories
{
    public class CustomerRepository: ICustomer
    {
        private readonly RetailContext _context;
        public CustomerRepository(RetailContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetCustomersWithRecentOrders(DateTime sinceDate)
        {
            return await _context.Customers.Where(c => c.Orders.Any(o => o.OrderDate >= sinceDate)).ToListAsync();
        }
        
        public async Task<Customer> GetCustomerWithHighestOrderCount()
        {
            return await _context.Customers.OrderByDescending(c => c.Orders.Count()).FirstOrDefaultAsync();
        }
        public async Task<Customer> GetCustomerWithMostSpentAmount()
        {
            return await _context.Customers.Select(c => new
            {
                Customer = c,
                TotalSpent = c.Orders.Sum(o => o.OrderItems.Sum(o => o.Product.Price * o.Quantity))
            })
            .OrderByDescending(c => c.TotalSpent)
            .Select(x => x.Customer)
            .FirstOrDefaultAsync();
        }
        
    }
}