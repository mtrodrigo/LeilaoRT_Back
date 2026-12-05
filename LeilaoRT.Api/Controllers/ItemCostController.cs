using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Mappers;
using LeilaoRT.Api.Services.Interfaces;
using LeilaoRT.Api.Services.Results;
using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeilaoRT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ItemCostController : ControllerBase
    {
        private readonly IItemCostService _itemCostService;
        public ItemCostController(IItemCostService itemCostService)
        {
            _itemCostService = itemCostService;
        }

        [HttpPost("{itemId}/costs")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(int itemId, CreateItemCostRequest request)
        {
            CreateItemCostsResult result = await _itemCostService.Create(itemId, request);

            if (!result.Success)
            {
                switch(result.Error)
                {
                    case CreateItemCostError.ItemNotFound:
                        return NotFound(new ErrorResponse 
                            {
                                StatusCode = StatusCodes.Status404NotFound,
                                Message = "Item not found"
                            });
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError,
                                  new ErrorResponse
                                  {
                                      StatusCode = StatusCodes.Status500InternalServerError,
                                      Message = "Unexpected error while creating the item cost."
                                  });
                }
            }

            if (result.ItemCost == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                                  new ErrorResponse 
                                    {
                                        StatusCode = StatusCodes.Status500InternalServerError,
                                        Message = "Unexpected error while creating the item cost."
                                    });
            }

            ItemCost itemCost = result.ItemCost;

            return CreatedAtAction(nameof(GetById),
                                   new { id = itemCost.Id },
                                   ItemCostMapper.ToResponse(itemCost));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            ItemCost? itemCost = await _itemCostService.GetById(id);
            if (itemCost == null)
            {
                return NotFound( new ErrorResponse 
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Item cost not found"
                    });
            }

            return Ok(ItemCostMapper.ToResponse(itemCost));
        }

        [HttpGet("item/{itemId}")]
        public async Task<IActionResult> GetByItemId(int itemId)
        {
            GetItemCostsResult result = await _itemCostService.GetByItemId(itemId);
            if (!result.Success)
            {
                return NotFound(new ErrorResponse
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "Item not found"
                });
            }
            List<ItemCostResponse> response = result.Costs
                .Select(itemCost => ItemCostMapper.ToResponse(itemCost))
                .ToList();
            return Ok(response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _itemCostService.Delete(id);
            if (deleted)
                return NoContent();
            return NotFound(new ErrorResponse
            {
                StatusCode = StatusCodes.Status404NotFound,
                Message = "Cost not found"
            });

        }
    }
}
