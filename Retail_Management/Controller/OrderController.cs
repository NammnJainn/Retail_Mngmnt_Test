using Retail_Management.Interfaces;
using Retail_Management.Models;
using Microsoft.AspNetCore.Mvc;

namespace Retail_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class OrderController : ControllerBase
    {
        private readonly IOrder _repo;

        public OrderController(IOrder repo)
        {
            _repo = repo;
        }

        [HttpGet("by-customer/{customerId}")]
        public async Task<IActionResult> Get1([FromRoute] int customerId)
        {
            var result = await _repo.GetOrdersByCustomer(customerId);
            return result.Any() ? Ok(result) : NotFound("No records found");
        }
        
        [HttpGet("by-date-range")]
        public async Task<IActionResult> Get2([FromQuery] DateTime startDate, DateTime endDate)
        {
            var result = await _repo.GetOrdersInDateRange(startDate, endDate);
            return result.Any() ? Ok(result) : NotFound("No records found");
        }
        
        [HttpGet("highest-total-amount")]
        public async Task<IActionResult> Get3()
        {
            var result = await _repo.GetOrderWithHighestTotalAmount();
            return result != null ? Ok(result) : NotFound("No records found");
        }
    }
}