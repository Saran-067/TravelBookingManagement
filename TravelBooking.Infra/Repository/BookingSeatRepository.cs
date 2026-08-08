using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;
using Microsoft.EntityFrameworkCore;
using TravelBooking.Infra.Data;

namespace TravelBooking.Infra.Repository
{
        public class BookingSeatRepository : IBookingSeatRepository
        {
            private readonly ApplicationDbContext _context;

            public BookingSeatRepository(ApplicationDbContext context)
            {
                _context = context;
            }

            public async Task<IEnumerable<BookingSeat>> GetAllAsync()
            {
                return await _context.BookingSeats.ToListAsync();
            }

            public async Task<BookingSeat?> GetByIdAsync(
                int bookingId,
                int busId,
                string seatNumber)
            {
                return await _context.BookingSeats
                    .FirstOrDefaultAsync(bs =>
                        bs.BookingId == bookingId &&
                        bs.BusId == busId &&
                        bs.SeatNumber == seatNumber);
            }

            public async Task AddAsync(BookingSeat bookingSeat)
            {
                await _context.BookingSeats.AddAsync(bookingSeat);
                await _context.SaveChangesAsync();
            }

            public async Task UpdateAsync(BookingSeat bookingSeat)
            {
                _context.BookingSeats.Update(bookingSeat);
                await _context.SaveChangesAsync();
            }

            public async Task DeleteAsync(
                int bookingId,
                int busId,
                string seatNumber)
            {
                var bookingSeat = await GetByIdAsync(
                    bookingId,
                    busId,
                    seatNumber);

                if (bookingSeat != null)
                {
                    _context.BookingSeats.Remove(bookingSeat);
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
