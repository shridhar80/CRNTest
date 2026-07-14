using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _itemService;
        private readonly ILogger<ItemsController> _logger;

        public ItemsController(
            IItemService itemService,
            ILogger<ItemsController> logger)
        {
            _itemService = itemService;
            _logger = logger;
        }

        // GET: api/items?pageNumber=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var items = await _itemService.GetAllItemsAsync(pageNumber, pageSize);

                if (items == null || !items.Any())
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = "No items found."
                    });
                }

                return Ok(items);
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

        // GET: api/items/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var item = await _itemService.GetItemByIdAsync(id);

                if (item == null)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Item with Id {id} not found."
                    });
                }

                return Ok(item);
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

        // POST: api/items
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateItemDto createItemDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var item = await _itemService.CreateItemAsync(createItemDto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = item.Id },
                    new
                    {
                        Success = true,
                        Message = "Item created successfully."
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

        // PUT: api/items/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateItemDto updateItemDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var updated = await _itemService.UpdateItemAsync(id, updateItemDto);

                if (!updated)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Item with Id {id} not found."
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Item updated successfully."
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

        // DELETE: api/items/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _itemService.DeleteItemAsync(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        Success = false,
                        Message = $"Item with Id {id} not found."
                    });
                }

                return Ok(new
                {
                    Success = true,
                    Message = "Item deleted successfully."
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
    }
}
