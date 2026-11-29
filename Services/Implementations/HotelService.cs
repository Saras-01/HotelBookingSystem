using HotelBooking.API.DTOs.Hotel;
using HotelBooking.API.Models;
using HotelBooking.API.Repositories.Interfaces;
using HotelBooking.API.Services.Interfaces;

namespace HotelBooking.API.Services.Implementations
{
    public class HotelService : IHotelService
    {
        private readonly IHotelRepository _repository;

        public HotelService(IHotelRepository repository)
        {
            _repository = repository;
        }

        // Get All Hotels
        public async Task<List<HotelResponseDto>> GetAllAsync()
        {
            var hotels = await _repository.GetAllAsync();

            return hotels.Select(h => MapToDto(h)).ToList();
        }

        // Get Hotel By ID
        public async Task<HotelResponseDto?> GetByIdAsync(int id)
        {
            var hotel = await _repository.GetByIdAsync(id);

            if (hotel == null)
                return null;

            return MapToDto(hotel);
        }

        // Create Hotel
        public async Task<HotelResponseDto> CreateAsync(
            CreateHotelDto dto)
        {
            var hotel = new Hotel
            {
                HotelName = dto.HotelName,
                Description = dto.Description,
                Address = dto.Address,
                City = dto.City,
                State = dto.State,
                Country = dto.Country,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Rating = dto.Rating
            };

            var createdHotel = await _repository.AddAsync(hotel);

            return MapToDto(createdHotel);
        }

        // Update Hotel
        public async Task<HotelResponseDto?> UpdateAsync(
            int id,
            UpdateHotelDto dto)
        {
            var hotel = await _repository.GetByIdAsync(id);

            if (hotel == null)
                return null;

            hotel.HotelName = dto.HotelName;
            hotel.Description = dto.Description;
            hotel.Address = dto.Address;
            hotel.City = dto.City;
            hotel.State = dto.State;
            hotel.Country = dto.Country;
            hotel.PhoneNumber = dto.PhoneNumber;
            hotel.Email = dto.Email;
            hotel.Rating = dto.Rating;

            await _repository.UpdateAsync(hotel);

            return MapToDto(hotel);
        }

        // Delete Hotel
        public async Task<bool> DeleteAsync(int id)
        {
            var hotel = await _repository.GetByIdAsync(id);

            if (hotel == null)
                return false;

            await _repository.DeleteAsync(hotel);

            return true;
        }

        // Mapping Method
        private static HotelResponseDto MapToDto(Hotel hotel)
        {
            return new HotelResponseDto
            {
                HotelId = hotel.HotelId,
                HotelName = hotel.HotelName,
                Description = hotel.Description,
                Address = hotel.Address,
                City = hotel.City,
                State = hotel.State,
                Country = hotel.Country,
                PhoneNumber = hotel.PhoneNumber,
                Email = hotel.Email,
                Rating = hotel.Rating,
                CreatedAt = hotel.CreatedAt
            };
        }
    }
}