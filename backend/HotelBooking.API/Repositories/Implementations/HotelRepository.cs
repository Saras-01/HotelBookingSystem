using HotelBooking.API.Data;
using HotelBooking.API.Models;
using HotelBooking.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.API.Repositories.Implementations
{
    public class HotelRepository : IHotelRepository
    {
        private readonly ApplicationDbContext _context;

        public HotelRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get All Hotels
        public async Task<List<Hotel>> GetAllAsync()
        {
            return await _context.Hotels
                .Where(h => h.IsActive)
                .ToListAsync();
        }

        // Get Hotel By ID
        public async Task<Hotel?> GetByIdAsync(int id)
        {
            return await _context.Hotels
                .FirstOrDefaultAsync(h =>
                    h.HotelId == id && h.IsActive);
        }

        // Add Hotel
        public async Task<Hotel> AddAsync(Hotel hotel)
        {
            await _context.Hotels.AddAsync(hotel);

            await _context.SaveChangesAsync();

            return hotel;
        }

        // Update Hotel
        public async Task UpdateAsync(Hotel hotel)
        {
            _context.Hotels.Update(hotel);

            await _context.SaveChangesAsync();
        }

        // Delete Hotel (Soft Delete)
        public async Task DeleteAsync(Hotel hotel)
        {
            hotel.IsActive = false;

            await _context.SaveChangesAsync();
        }
    }
}