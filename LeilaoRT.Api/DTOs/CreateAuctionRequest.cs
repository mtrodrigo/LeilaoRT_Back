using System.ComponentModel.DataAnnotations;

namespace LeilaoRT.Api.DTOs
{
    public class CreateAuctionRequest
    {
        [Required]
        [StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string Organizer { get; set; } = string.Empty;

        [Required]
        public DateTime AuctionDate { get; set; }

        [Required]
        [StringLength(2, MinimumLength = 2)]
        public string StateCode { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string CityName { get; set; } = string.Empty;
    }
}
