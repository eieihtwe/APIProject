using APIProject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        static List<Customer> _customer = new List<Customer>()
        {
            new Customer(){Id=1, Name="Andrew",Email="andrew@gmail.com",Phone="+13422304987"},
            new Customer(){Id=2, Name="Tom",Email="Tom@gmail.com",Phone="+9523787383"}
        };
        [HttpGet]
        public IEnumerable<Customer> Get()
        {
            return _customer;
        }
        [HttpPost]
        public IActionResult Post([FromBody] Customer customer)
        {
            if (ModelState.IsValid)
            {
                _customer.Add(customer);
                return Ok();
            }
            return BadRequest(ModelState);
        }
    }
}
