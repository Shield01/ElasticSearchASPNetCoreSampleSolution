using ElasticSearchASPNetCoreSample.Model;
using ElasticSearchASPNetCoreSample.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ElasticSearchASPNetCoreSample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ILogger<ProductsController> _logger;
        private readonly IElasticService _elasticService;

        public ProductsController(ILogger<ProductsController> logger, IElasticService elasticService) {
            _logger = logger;
            _elasticService = elasticService;
        }

        [HttpPost("create-index")]
        public async Task<IActionResult> CreateIndex(string indexName)
        {
            await _elasticService.CreateIndexIfNotExistAsync(indexName);
            return Ok($"Index ({indexName}) created or already exists");
        }

        [HttpPost("add-product")]
        public async Task<IActionResult> AddProduct([FromBody] Product product)
        {
            var result = await _elasticService.AddOrUpdate(product);
            return result ? Ok("Product added or updated Successfully.") : StatusCode(500, "Something went wrong");
        }

        [HttpPut("update-product")]
        public async Task<IActionResult> UpdateProduct([FromBody] Product product)
        {
            var result = await _elasticService.AddOrUpdate(product);
            return result ? Ok("Product added or updated Successfully.") : StatusCode(500, "Something went wrong");
        }

        [HttpGet("get-product/{productId}")]
        public async Task<IActionResult> GetProduct(Guid productId)
        {
            var product = await _elasticService.Get(productId);
            return product != null ? Ok(product) : NotFound("Product not found");
        }

        [HttpGet("get-all-products")]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _elasticService.GetAllProducts();
            return products != null ? Ok(products) : StatusCode(500, "Error retrieving products");
        }

        [HttpDelete("delete-product/{productId}")]
        public async Task<IActionResult> DeleteProduct(Guid productId)
        {
            var result = await _elasticService.DeleteProduct(productId);
            return result ? Ok("Product deleted successfully") : StatusCode(500, "Error deleting product");
        }

        [HttpDelete("delete-all-products")]
        public async Task<IActionResult> DeleteAllProduct()
        {
            await _elasticService.DeleteAll();
            return Ok("All products deleted successfully");
        }
    }
}
