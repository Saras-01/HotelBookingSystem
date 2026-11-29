using HotelBooking.API.Models;

namespace HotelBooking.API.Repositories.Interfaces
{
    public interface IHotelRepository
    {
        Task<List<Hotel>> GetAllAsync();

        Task<Hotel?> GetByIdAsync(int id);

        Task<Hotel> AddAsync(Hotel hotel);

        Task UpdateAsync(Hotel hotel);

        Task DeleteAsync(Hotel hotel);
    }
}