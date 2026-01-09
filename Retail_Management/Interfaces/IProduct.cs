using Retail_Management.Models;

namespace Retail_Management.Interfaces
{
    public interface IProduct
    {
        Task<bool> AddProduct(Product product);
        Task<bool> UpdateProduct(int id, decimal price);
        Task<bool> DeleteProduct(int id);
        Task<Product> GetProductWithHighestOrderQuantity();
    }
}