namespace HotelBooking.API.DTOs.Hotel
{
    public class HotelResponseDto
    {
        public int HotelId { get; set; }

        public string HotelName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string Address { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        public decimal Rating { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}