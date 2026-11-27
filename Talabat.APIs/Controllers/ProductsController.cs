using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Talabat.Core.Entities;
using Talabat.Core.RepositoriesInterfaces;

namespace Talabat.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : BaseAPIController
    {
        private readonly IGenericRepository<Product> _productRepo;

        public ProductsController(IGenericRepository<Product> ProductRepo)
        {
            _productRepo = ProductRepo;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var Product =await _productRepo.GetAllAsync();

            //JsonResult result = new JsonResult(Product);
            //OkResult result = new OkResult();
            //OkObjectResult result = new OkObjectResult(Product);
            //result.ContentTypes = new Microsoft.AspNetCore.Mvc.Formatters.MediaTypeCollection();
            //result.StatusCode = 200;
            //return result;

            return Ok(Product);
        }

        [HttpGet(template:"{id}")]
        public async Task<ActionResult<Product>> GetProductById(int Id)
        {
            var Product =await _productRepo.GetAsync(Id);

            if (Product is null)
            {
                return NotFound();
            }
            else
            {
                return Ok(Product);
            }
        }
    }
}
