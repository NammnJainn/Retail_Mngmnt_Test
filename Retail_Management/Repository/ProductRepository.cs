using Retail_Management.Data;
using Retail_Management.Models;
using Retail_Management.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Retail_Management.Repositories
{
    public class ProductRepository : IProduct
    {
        private readonly RetailContext _context;
        public ProductRepository(RetailContext context)
        {
            _context = context;
        }

        public async Task<bool> AddProduct(Product product)
        {
            if (_context.Products.Any(p => p.Id == product.Id)) return false;
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateProduct(int id, decimal price)
        {
            var item = await _context.Products.FindAsync(id);
            if (item == null)
            {
                return false;
            }

            item.Price = price;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProduct(int id)
        {
            var item = await _context.Products.FindAsync(id);
            if (item == null)
            {
                return false;
            }

            _context.Products.Remove(item);
            return true;
        }

        public async Task<Product> GetProductWithHighestOrderQuantity()
        {
            return await _context.Products.Select(p => new
            {
                Product = p,
                TotalQuantity = p.OrderItems.Sum(o => o.Quantity)
            })
            .OrderByDescending(x => x.TotalQuantity)
            .Select(p => p.Product)
            .FirstOrDefaultAsync();
        }
    }
}