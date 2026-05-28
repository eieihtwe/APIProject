using APIProject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        static List<Product> _products = new List<Product>()
        {
            new Product{Id=1, Name ="Laptop", Price=2000},
            new Product{Id=2, Name="Mobile", Price=1200}
        };

        [HttpGet]
        public IEnumerable<Product> GetProduct()
        {
            return _products;
        }
        [HttpPost]
        public void Post([FromBody] Product product)
        {
            _products.Add(product);
        }
        [HttpPut("{id}")]
        public void PutProduct(int id, [FromBody] Product product)
        {
            _products[id] = product;          
        }
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            _products.RemoveAt(id);
        }
    }
}
