using HotelBooking.API.DTOs.Hotel;
using HotelBooking.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelController : ControllerBase
    {
        private readonly IHotelService _hotelService;

        public HotelController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }

        // GET: api/Hotel
        [HttpGet]
        public async Task<IActionResult> GetAllHotels()
        {
            var hotels = await _hotelService.GetAllAsync();

            return Ok(hotels);
        }

        // GET: api/Hotel/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHotelById(int id)
        {
            var hotel = await _hotelService.GetByIdAsync(id);

            if (hotel == null)
                return NotFound(new
                {
                    message = "Hotel not found"
                });

            return Ok(hotel);
        }

        // POST: api/Hotel
        [HttpPost]
        public async Task<IActionResult> CreateHotel(
            [FromBody] CreateHotelDto dto)
        {
            var hotel = await _hotelService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetHotelById),
                new { id = hotel.HotelId },
                hotel);
        }

        // PUT: api/Hotel/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHotel(
            int id,
            [FromBody] UpdateHotelDto dto)
        {
            var hotel = await _hotelService.UpdateAsync(id, dto);

            if (hotel == null)
                return NotFound(new
                {
                    message = "Hotel not found"
                });

            return Ok(hotel);
        }

        // DELETE: api/Hotel/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHotel(int id)
        {
            var result = await _hotelService.DeleteAsync(id);

            if (!result)
                return NotFound(new
                {
                    message = "Hotel not found"
                });

            return Ok(new
            {
                message = "Hotel deleted successfully"
            });
        }
    }
}