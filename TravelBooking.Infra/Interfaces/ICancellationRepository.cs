using Microsoft.EntityFrameworkCore.Storage;
using TravelBooking.Infra.Models;

namespace TravelBooking.Infra.Interfaces;

public interface ICancellationRepository
{
    Task<IEnumerable<Cancellation>> GetAllAsync();

    Task<Cancellation?> GetByIdAsync(
        int cancellationId);

    Task<Cancellation?> GetByBookingIdAsync(
        int bookingId);

    Task<Cancellation?> GetByTransactionIdAsync(
        string transactionId);

    Task<IEnumerable<Cancellation>>
        GetByUserIdAsync(
            int userId);

    Task<IEnumerable<Cancellation>>
        GetByOperatorIdAsync(
            int operatorId);

    Task AddAsync(Cancellation cancellation);

    Task UpdateAsync(Cancellation cancellation);

    Task<IDbContextTransaction>
        BeginTransactionAsync();

    Task SaveChangesAsync();
}