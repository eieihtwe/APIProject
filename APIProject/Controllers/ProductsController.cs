using APIProject.Data;
using APIProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private ApiDbContext _dbContext;
        public ProductsController(ApiDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        // GET: api/<ProductsController>
        [HttpGet]
        public IEnumerable<Product> Get()
        {
            return _dbContext.Products;
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var product = _dbContext.Products.Find(id);
            if(product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        // POST api/<ProductsController>
        [HttpPost]
        public IActionResult Post([FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _dbContext.Products.Add(product);
            _dbContext.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }

        // PUT api/<ProductsController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if(id  != product.Id)
            {
                return BadRequest();
            }
            try
            {
                _dbContext.Products.Update(product);
                _dbContext.SaveChanges();
                return Ok("Product updated...");
            }
            catch (Exception)
            {
                return NotFound("No record found against this id..");
            }
            
        }

        // DELETE api/<ProductsController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _dbContext.Products.Find(id);
            if(product == null)
            {
                return NotFound("No record found...");
            }
            _dbContext.Products.Remove(product);
            _dbContext.SaveChanges(true);
            return Ok("Product deleted...");
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> sortProduct()
        {
            var products = await (from product in _dbContext.Products
                                  orderby product.Id descending
                                  select new
                                  {
                                      ProductName = product.Name,
                                      ProductPrice = product.Price
                                  }).ToListAsync();
            return Ok(products);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllProducts(int? pageNumber, int? pageSize)
        {
            int currentPageNum = pageNumber ?? 1;
            int currentPageSize = pageSize ?? 3;
            var products = await (from product in _dbContext.Products
                                  select new
                                  {
                                      ProductName = product.Name,
                                      ProductPrice = product.Price
                                  }).ToListAsync();
            return Ok(products.Skip((currentPageNum - 1) * currentPageSize).Take(currentPageSize));
        }
    }
}
