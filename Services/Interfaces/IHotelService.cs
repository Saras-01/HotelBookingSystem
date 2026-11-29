using HotelBooking.API.DTOs.Hotel;

namespace HotelBooking.API.Services.Interfaces
{
    public interface IHotelService
    {
        Task<List<HotelResponseDto>> GetAllAsync();

        Task<HotelResponseDto?> GetByIdAsync(int id);

        Task<HotelResponseDto> CreateAsync(CreateHotelDto dto);

        Task<HotelResponseDto?> UpdateAsync(
            int id,
            UpdateHotelDto dto);

        Task<bool> DeleteAsync(int id);
    }
}