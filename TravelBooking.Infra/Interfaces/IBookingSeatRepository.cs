using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces
{
        public interface IBookingSeatRepository
        {
            Task<IEnumerable<BookingSeat>> GetAllAsync();

            Task<BookingSeat?> GetByIdAsync(
                int bookingId,
                int busId,
                string seatNumber);

            Task AddAsync(BookingSeat bookingSeat);
            Task UpdateAsync(BookingSeat bookingSeat);

            Task DeleteAsync(
                int bookingId,
                int busId,
                string seatNumber);
        }
    }

