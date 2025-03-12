using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestFullApiDemo.Infrastructure;
using RestFullApiDemo.Models;

namespace RestFullApiDemo.Controllers
{
    [Authorize(Roles ="Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProduct _product;

        public ProductController(IProduct product)
        {
            _product = product;
        }
        [HttpGet]
        public IActionResult GetProduct(string sortPrice)
        {
            IEnumerable<Product> product;
            switch (sortPrice)
            {
                case "desc":
                    product = (IEnumerable<Product>) _product.Get()
                        .OrderByDescending(x => x.Price);
                    break;
                case "asc":
                    product = (IEnumerable<Product>)_product.Get()
                        .OrderBy(x => x.Price);
                    break;
                default:
                    product = (IEnumerable<Product>) _product.Get();
                    break;
            }
            return Ok(product);
        }
        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = _product.GetById(id);
            if(product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }
        [HttpPost]
        public IActionResult Create([FromBody]Product product)
        {
            _product.Insert(product);
            
            return CreatedAtAction("GetProduct", new {id=product.Id}, product);
        }
        [HttpPut]
        public IActionResult UpdateProduct(Product product)
        {
             
            _product.Update(product);
            return Ok();
        }
        [HttpDelete]
        public IActionResult DeleteProduct(int id)
        {
            var product = _product.GetById(id);
            _product.Delete(product);
            return Ok();
        }
    }
}
