using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            IProductService productService,
            ILogger<ProductsController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        // GET: api/products?pageNumber=1&pageSize=10
        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var products = await _productService.GetAllProductsAsync(pageNumber, pageSize);

                if (products == null || !products.Any())
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "No products found."
                    });
                }

                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error occurred in {Method}",
                    nameof(GetAll));

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        Success = false,
                        Message = "An unexpected error occurred."
                    });
            }
        }

        // GET: api/products/5
        [Authorize(Roles = "Admin,User")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);

                if (product == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Product with Id {id} not found."
                    });
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error occurred in {Method} for Id {Id}",
                    nameof(GetById), id);

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        Success = false,
                        Message = "An unexpected error occurred."
                    });
            }
        }

        // POST: api/products
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDto createProductDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var product = await _productService.CreateProductAsync(createProductDto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = product.Id },
                    new
                    {
                        Success = true,
                        Message = "Product created successfully."
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error occurred in {Method}",
                    nameof(Create));

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        Success = false,
                        Message = "An unexpected error occurred."
                    });
            }
        }

        // PUT: api/products/5
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateProductDto updateProductDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var updated = await _productService.UpdateProductAsync(id, updateProductDto);

                if (!updated)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Product with Id {id} not found."
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Product updated successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error occurred in {Method} for Id {Id}",
                    nameof(Update), id);

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        Success = false,
                        Message = "An unexpected error occurred."
                    });
            }
        }

        // DELETE: api/products/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _productService.DeleteProductAsync(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Product with Id {id} not found."
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Product deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error occurred in {Method} for Id {Id}",
                    nameof(Delete), id);

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        Success = false,
                        Message = "An unexpected error occurred."
                    });
            }
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet("by-name/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            try
            {
                var product = await _productService.GetProductByNameAsync(name);

                if (product == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Product '{name}' not found."
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Product retrieved successfully.",
                    Data = product
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Something went wrong in {Method}",
                    nameof(GetByName));

                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        Success = false,
                        Message = ex.Message
                    });
            }
        }
    }
}
