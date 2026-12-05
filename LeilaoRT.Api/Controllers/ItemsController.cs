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
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _itemService;

        public ItemsController(IItemService itemService)
        {
            _itemService = itemService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateItemRequest request)
        {
            CreateItemResult result = await _itemService.Create(request);

            if (!result.Success)
            {
                switch (result.Error)
                {
                    case CreateItemError.AuctionNotFound:
                        return NotFound(new ErrorResponse
                        {
                            Message = "Auction not found",
                            StatusCode = StatusCodes.Status404NotFound
                        });
                    case CreateItemError.CategoryNotFound:
                        return NotFound(new ErrorResponse
                        {
                            Message = "Category not found",
                            StatusCode = StatusCodes.Status404NotFound
                        });
                    case CreateItemError.DuplicateLot:
                        return Conflict(new ErrorResponse
                        {
                            Message = "An item with this lot number already exists in this auction.",
                            StatusCode = StatusCodes.Status409Conflict
                        });
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new ErrorResponse
                            {
                                Message = "Unexpected error while creating the item.",
                                StatusCode = StatusCodes.Status500InternalServerError
                            });
                }
            }
            if (result.Item == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ErrorResponse
                    {
                        Message = "Unexpected error while creating the item.",
                        StatusCode = StatusCodes.Status500InternalServerError
                    });
            }

            Item item = result.Item;
           
            return CreatedAtAction(nameof(GetById),
                                   new {id = item.Id},
                                   ItemMapper.ToResponse(item));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) 
        {
            Item? item = await _itemService.GetById(id);
            if (item == null)
            {
                return NotFound(new ErrorResponse
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Item not found"
                    });
            }

            return Ok(ItemMapper.ToResponse(item));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<Item> items = await _itemService.GetAll();
            List<ItemResponse> response = items
                .Select(item => ItemMapper.ToResponse(item))
                .ToList();

            return Ok(response);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, UpdateItemRequest request)
        {
            UpdateItemResult result = await _itemService.Update(id, request);
            
            if (!result.Success)
            {
                switch (result.Error)
                {
                    case UpdateItemError.ItemNotFound:
                        return NotFound(new ErrorResponse
                        {
                            Message = "Item not found",
                            StatusCode = StatusCodes.Status404NotFound
                        });
                    case UpdateItemError.AuctionNotFound:
                        return NotFound(new ErrorResponse
                        {
                            Message = "Auction not found",
                            StatusCode = StatusCodes.Status404NotFound
                        });
                    case UpdateItemError.CategoryNotFound:
                        return NotFound(new ErrorResponse
                        {
                            Message = "Category not found",
                            StatusCode = StatusCodes.Status404NotFound
                        });
                    case UpdateItemError.DuplicateLot:
                        return Conflict(new ErrorResponse
                        {
                            Message = "An item with this lot number already exists in this auction.",
                            StatusCode = StatusCodes.Status409Conflict
                        });
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new ErrorResponse
                            {
                                Message = "Unexpected error while updating the item.",
                                StatusCode = StatusCodes.Status500InternalServerError
                            });
                }
            }
            if (result.Item == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new ErrorResponse
                    {
                        Message = "Unexpected error while updating the item.",
                        StatusCode = StatusCodes.Status500InternalServerError
                    });
            }

            Item item = result.Item;

            return Ok(ItemMapper.ToResponse(item));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _itemService.Delete(id);
            if (deleted)
                 return NoContent();
       
            return NotFound(new ErrorResponse
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "Item not found"
                });
        }
    }
}
