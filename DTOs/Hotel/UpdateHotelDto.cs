using System.ComponentModel.DataAnnotations;

namespace HotelBooking.API.DTOs.Hotel
{
    public class UpdateHotelDto
    {
        [Required]
        [StringLength(100)]
        public string HotelName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string State { get; set; } = string.Empty;

        [Required]
        public string Country { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        [Range(0, 5)]
        public decimal Rating { get; set; }
    }
}