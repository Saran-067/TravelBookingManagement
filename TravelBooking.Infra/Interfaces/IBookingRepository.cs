using Microsoft.EntityFrameworkCore.Storage;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface IBookingRepository
{
    Task<IEnumerable<Booking>> GetAllAsync();

    Task<IEnumerable<Booking>> GetByUserIdAsync(
        int userId);

    Task<IEnumerable<Booking>> GetByOperatorIdAsync(
        int operatorId);

    Task<Booking?> GetByIdAsync(int bookingId);

    Task<Booking?> GetByIdAndUserIdAsync(
        int bookingId,
        int userId);

    Task AddAsync(Booking booking);

    Task AddBookingSeatAsync(
        BookingSeat bookingSeat);

    Task UpdateAsync(Booking booking);

    Task DeleteAsync(int bookingId);

    Task<IDbContextTransaction>
        BeginTransactionAsync();

    Task SaveChangesAsync();
}