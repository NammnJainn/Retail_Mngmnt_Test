using Retail_Management.Interfaces;
using Retail_Management.Models;
using Microsoft.AspNetCore.Mvc;

namespace Retail_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class CustomerController : ControllerBase
    {
        private readonly ICustomer _repo;

        public CustomerController(ICustomer repo)
        {
            _repo = repo;
        }

        [HttpGet("recent-orders")]
        public async Task<IActionResult> Get1([FromQuery] DateTime sinceDate)
        {
            var result = await _repo.GetCustomersWithRecentOrders(sinceDate);
            return result.Any() ? Ok(result) : NotFound();
        }

        [HttpGet("highest-order-count")]
        public async Task<IActionResult> Get2()
        {
            var result = await _repo.GetCustomerWithHighestOrderCount();
            if (result != null)
            {
                return Ok(result);
            }
            return NotFound("No records found");
        }

        [HttpGet("most-spent")]
        public async Task<IActionResult> Get3()
        {
            var result = await _repo.GetCustomerWithMostSpentAmount();
            if (result != null)
            {
                return Ok(result);
            }
            return NotFound("No records found");
        }

    }
}