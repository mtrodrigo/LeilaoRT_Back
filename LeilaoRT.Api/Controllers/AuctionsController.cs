using Microsoft.AspNetCore.Mvc;
using LeilaoRT.Domain.Entities;
using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Mappers;
using LeilaoRT.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace LeilaoRT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AuctionsController : ControllerBase
    {
        private readonly IAuctionService _auctionService;

        public AuctionsController(IAuctionService auctionService)
        {
            _auctionService = auctionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<Auction> auction = await _auctionService.GetAll();
            List<AuctionResponse> response = auction
                .Select(a => AuctionMapper.ToResponse(a))
                .ToList();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            Auction? auction = await _auctionService.GetById(id);

            if (auction == null)
            {
                return NotFound( new ErrorResponse 
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "Auction not found"
                });
            }
            return Ok(AuctionMapper.ToResponse(auction));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateAuctionRequest request)
        {
            Auction auction = await _auctionService.Create(request);
            return CreatedAtAction(nameof(GetById),
                                   new { id = auction.Id },
                                   AuctionMapper.ToResponse(auction));
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, UpdateAuctionRequest request)
        {
            Auction? auction = await _auctionService.Update(id, request);
            if (auction == null)
            {
                return NotFound( new ErrorResponse
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "Auction not found"
                });
            }
            return Ok(AuctionMapper.ToResponse(auction));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _auctionService.Delete(id);
            if (deleted)
            {
                return NoContent();
            }
            return NotFound(new ErrorResponse 
            { 
                StatusCode = StatusCodes.Status404NotFound,
                Message = "Auction not found" 
            });
        }
    }
}
