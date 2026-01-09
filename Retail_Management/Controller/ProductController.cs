using Retail_Management.Interfaces;
using Retail_Management.Models;
using Microsoft.AspNetCore.Mvc;

namespace Retail_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ProductController : ControllerBase
    {
        private readonly IProduct _repo;

        public ProductController(IProduct repo)
        {
            _repo = repo;
        }

        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct([FromBody] Product product)
        {
            var result = await _repo.AddProduct(product); 
            if (result == null)
            {
                return BadRequest("Product not added");
            }

            return Ok("Product Added Successfully!!");
        }

        [HttpPut("UpdateProductPrice/{id}/{price}")]
        public async Task<IActionResult> UpdateProductPrice([FromRoute] int id, decimal price)
        {
            var result = await _repo.UpdateProduct(id, price);
            if (result == null)
            {
                return BadRequest("Product not updated");
            }

            return Ok("Product Updated Successfully!!");
        }

        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] int id)
        {
            var result = await _repo.DeleteProduct(id);
            if (result == null)
            {
                return BadRequest("Product not deleted");
            }

            return Ok("Product Deleted Successfully!!");
        }

        [HttpGet("highest-order-quantity")]
        public async Task<IActionResult> Get1()
        {
            var result = await _repo.GetProductWithHighestOrderQuantity();
            if (result == null)
            {
                return NotFound("No product found");
            }

            return Ok(result);
        }
    }
}