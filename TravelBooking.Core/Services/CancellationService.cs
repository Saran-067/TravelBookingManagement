using AutoMapper;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Cancellation;
using TravelBooking.Core.Interface;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class CancellationService
    : ICancellationService
{
    private readonly ICancellationRepository
        _cancellationRepository;

    private readonly IBookingRepository
        _bookingRepository;

    private readonly IScheduleSeatRepository
        _scheduleSeatRepository;

    private readonly IUserRepository
        _userRepository;

    private readonly IBusOperatorRepository
        _busOperatorRepository;

    private readonly IMapper _mapper;

    public CancellationService(
        ICancellationRepository
            cancellationRepository,
        IBookingRepository bookingRepository,
        IScheduleSeatRepository
            scheduleSeatRepository,
        IUserRepository userRepository,
        IBusOperatorRepository
            busOperatorRepository,
        IMapper mapper)
    {
        _cancellationRepository =
            cancellationRepository;

        _bookingRepository =
            bookingRepository;

        _scheduleSeatRepository =
            scheduleSeatRepository;

        _userRepository =
            userRepository;

        _busOperatorRepository =
            busOperatorRepository;

        _mapper = mapper;
    }

    public async Task<IEnumerable<CancellationDto>>
        GetAllAsync()
    {
        var cancellations =
            await _cancellationRepository
                .GetAllAsync();

        return _mapper.Map<
            IEnumerable<CancellationDto>>(
                cancellations);
    }

    public async Task<CancellationDto?> GetByIdAsync(
        int cancellationId)
    {
        ValidateCancellationId(
            cancellationId);

        var cancellation =
            await _cancellationRepository
                .GetByIdAsync(
                    cancellationId);

        return cancellation is null
            ? null
            : _mapper.Map<CancellationDto>(
                cancellation);
    }

    public async Task<IEnumerable<CancellationDto>>
        GetMyCancellationsAsync(
            int currentUserId)
    {
        await EnsureCancellationUserAsync(
            currentUserId);

        var cancellations =
            await _cancellationRepository
                .GetByUserIdAsync(
                    currentUserId);

        return _mapper.Map<
            IEnumerable<CancellationDto>>(
                cancellations);
    }

    public async Task<IEnumerable<CancellationDto>>
        GetOperatorCancellationsAsync(
            int currentUserId)
    {
        var busOperator =
            await GetActiveBusOperatorAsync(
                currentUserId);

        var cancellations =
            await _cancellationRepository
                .GetByOperatorIdAsync(
                    busOperator.OperatorId);

        return _mapper.Map<
            IEnumerable<CancellationDto>>(
                cancellations);
    }

    public async Task<CancellationDto> RequestAsync(
        int currentUserId,
        CreateCancellationDto dto)
    {
        await EnsureCancellationUserAsync(
            currentUserId);

        var booking =
            await _bookingRepository
                .GetByIdAndUserIdAsync(
                    dto.BookingId,
                    currentUserId);

        if (booking is null)
        {
            throw new KeyNotFoundException(
                $"Booking with ID {dto.BookingId} " +
                "was not found for this user.");
        }

        if (!string.Equals(
                booking.BookingStatus,
                BookingStatuses.Confirmed,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Only a confirmed booking can be " +
                "submitted for cancellation.");
        }

        if (booking.Schedule.DepartureDateTime <=
            DateTime.UtcNow)
        {
            throw new InvalidOperationException(
                "A departed booking cannot be " +
                "cancelled.");
        }

        var successfulPayment =
            booking.Payments
                .FirstOrDefault(payment =>
                    string.Equals(
                        payment.PaymentStatus,
                        PaymentStatuses.Success,
                        StringComparison.OrdinalIgnoreCase));

        if (successfulPayment is null)
        {
            throw new InvalidOperationException(
                "A successful payment was not found " +
                "for this booking.");
        }

        var existingCancellation =
            await _cancellationRepository
                .GetByBookingIdAsync(
                    booking.BookingId);

        if (existingCancellation is not null)
        {
            throw new InvalidOperationException(
                "A cancellation request already exists " +
                "for this booking.");
        }

        var cancellation =
            new Cancellation
            {
                BookingId =
                    booking.BookingId,

                CancelReason =
                    dto.CancelReason.Trim(),

                RefundAmount =
                    null,

                CancellationDate =
                    DateTime.UtcNow,

                RefundDate =
                    null,

                Status =
                    CancellationStatuses.Requested,

                RefundMethod =
                    null,

                TransactionId =
                    null
            };

        booking.BookingStatus =
            BookingStatuses
                .CancellationRequested;

        await using var transaction =
            await _cancellationRepository
                .BeginTransactionAsync();

        try
        {
            await _cancellationRepository.AddAsync(
                cancellation);

            await _bookingRepository.UpdateAsync(
                booking);

            await _cancellationRepository
                .SaveChangesAsync();

            await transaction.CommitAsync();

            return _mapper.Map<CancellationDto>(
                cancellation);
        }
        catch
        {
            await transaction.RollbackAsync();

            throw;
        }
    }

    public async Task<CancellationDto> ApproveAsync(
        int currentUserId,
        int cancellationId,
        ApproveCancellationDto dto)
    {
        ValidateCancellationId(
            cancellationId);

        var busOperator =
            await GetActiveBusOperatorAsync(
                currentUserId);

        var cancellation =
            await _cancellationRepository
                .GetByIdAsync(
                    cancellationId);

        if (cancellation is null)
        {
            throw new KeyNotFoundException(
                $"Cancellation with ID " +
                $"{cancellationId} was not found.");
        }

        var booking =
            cancellation.Booking;

        EnsureOperatorOwnership(
            booking,
            busOperator.OperatorId);

        if (!string.Equals(
                cancellation.Status,
                CancellationStatuses.Requested,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Only a requested cancellation can " +
                "be approved.");
        }

        if (!string.Equals(
                booking.BookingStatus,
                BookingStatuses
                    .CancellationRequested,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The booking is not waiting for " +
                "cancellation approval.");
        }

        var successfulPayment =
            booking.Payments
                .FirstOrDefault(payment =>
                    string.Equals(
                        payment.PaymentStatus,
                        PaymentStatuses.Success,
                        StringComparison.OrdinalIgnoreCase));

        if (successfulPayment is null)
        {
            throw new InvalidOperationException(
                "A successful payment was not found " +
                "for this booking.");
        }

        if (dto.RefundAmount >
            successfulPayment.Amount)
        {
            throw new InvalidOperationException(
                "Refund amount cannot exceed the " +
                "successful payment amount.");
        }

        var existingTransaction =
            await _cancellationRepository
                .GetByTransactionIdAsync(
                    dto.TransactionId);

        if (existingTransaction is not null &&
            existingTransaction.CancellationId !=
                cancellationId)
        {
            throw new InvalidOperationException(
                "The refund transaction ID is already " +
                "used by another cancellation.");
        }

        await using var transaction =
            await _cancellationRepository
                .BeginTransactionAsync();

        try
        {
            foreach (var bookingSeat in
                     booking.BookingSeats)
            {
                var scheduleSeat =
                    await _scheduleSeatRepository
                        .GetByIdAsync(
                            bookingSeat.ScheduleId,
                            bookingSeat.BusId,
                            bookingSeat.SeatNumber);

                if (scheduleSeat is null)
                {
                    throw new KeyNotFoundException(
                        $"Schedule seat " +
                        $"'{bookingSeat.SeatNumber}' " +
                        "was not found.");
                }

                scheduleSeat.SeatStatus =
                    SeatStatuses.Available;

                await _scheduleSeatRepository
                    .UpdateAsync(scheduleSeat);
            }

            cancellation.RefundAmount =
                dto.RefundAmount;

            cancellation.RefundMethod =
                NormalizeRefundMethod(
                    dto.RefundMethod);

            cancellation.TransactionId =
                dto.TransactionId.Trim();

            cancellation.RefundDate =
                DateTime.UtcNow;

            cancellation.Status =
                CancellationStatuses.Refunded;

            booking.BookingStatus =
                BookingStatuses.Cancelled;

            await _cancellationRepository
                .UpdateAsync(cancellation);

            await _bookingRepository.UpdateAsync(
                booking);

            await _cancellationRepository
                .SaveChangesAsync();

            await transaction.CommitAsync();

            return _mapper.Map<CancellationDto>(
                cancellation);
        }
        catch
        {
            await transaction.RollbackAsync();

            throw;
        }
    }

    public async Task<CancellationDto> RejectAsync(
        int currentUserId,
        int cancellationId,
        RejectCancellationDto dto)
    {
        ValidateCancellationId(
            cancellationId);

        var busOperator =
            await GetActiveBusOperatorAsync(
                currentUserId);

        var cancellation =
            await _cancellationRepository
                .GetByIdAsync(
                    cancellationId);

        if (cancellation is null)
        {
            throw new KeyNotFoundException(
                $"Cancellation with ID " +
                $"{cancellationId} was not found.");
        }

        var booking =
            cancellation.Booking;

        EnsureOperatorOwnership(
            booking,
            busOperator.OperatorId);

        if (!string.Equals(
                cancellation.Status,
                CancellationStatuses.Requested,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Only a requested cancellation can " +
                "be rejected.");
        }

        await using var transaction =
            await _cancellationRepository
                .BeginTransactionAsync();

        try
        {
            var originalReason =
                cancellation.CancelReason?.Trim();

            cancellation.CancelReason =
                string.IsNullOrWhiteSpace(
                    originalReason)
                    ? $"Rejected: " +
                      dto.RejectionReason.Trim()
                    : originalReason +
                      $" | Rejected: " +
                      dto.RejectionReason.Trim();

            cancellation.Status =
                CancellationStatuses.Rejected;

            cancellation.RefundAmount =
                null;

            cancellation.RefundMethod =
                null;

            cancellation.TransactionId =
                null;

            cancellation.RefundDate =
                null;

            booking.BookingStatus =
                BookingStatuses.Confirmed;

            await _cancellationRepository
                .UpdateAsync(cancellation);

            await _bookingRepository.UpdateAsync(
                booking);

            await _cancellationRepository
                .SaveChangesAsync();

            await transaction.CommitAsync();

            return _mapper.Map<CancellationDto>(
                cancellation);
        }
        catch
        {
            await transaction.RollbackAsync();

            throw;
        }
    }

    private async Task EnsureCancellationUserAsync(
        int currentUserId)
    {
        if (currentUserId <= 0)
        {
            throw new UnauthorizedAccessException(
                "The authenticated user ID is invalid.");
        }

        var user =
            await _userRepository.GetByIdAsync(
                currentUserId);

        if (user is null)
        {
            throw new KeyNotFoundException(
                "The authenticated user was not found.");
        }

        var canCancel =
            user.RoleId == RoleIds.Passenger ||
            user.RoleId == RoleIds.BusOperator;

        if (!canCancel)
        {
            throw new UnauthorizedAccessException(
                "Only Customers and Bus Operators can " +
                "request cancellation for their own " +
                "bookings.");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "The user account is inactive.");
        }
    }

    private async Task<BusOperator>
        GetActiveBusOperatorAsync(
            int currentUserId)
    {
        if (currentUserId <= 0)
        {
            throw new UnauthorizedAccessException(
                "The authenticated user ID is invalid.");
        }

        var busOperator =
            await _busOperatorRepository
                .GetByUserIdAsync(
                    currentUserId);

        if (busOperator is null)
        {
            throw new KeyNotFoundException(
                "Bus Operator profile was not found.");
        }

        if (!string.Equals(
                busOperator.Status,
                "Active",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException(
                "The Bus Operator profile is inactive.");
        }

        return busOperator;
    }

    private static void EnsureOperatorOwnership(
        Booking booking,
        int operatorId)
    {
        if (booking.Schedule.Bus.OperatorId !=
            operatorId)
        {
            throw new UnauthorizedAccessException(
                "You cannot manage cancellation for " +
                "another Bus Operator's booking.");
        }
    }

    private static string NormalizeRefundMethod(
        string refundMethod)
    {
        if (string.IsNullOrWhiteSpace(refundMethod))
        {
            throw new ArgumentException(
                "Refund method is required.");
        }

        return refundMethod
            .Trim()
            .ToLowerInvariant()
            switch
        {
            "upi" => "UPI",
            "cash" => "Cash",
            "credit card" => "Credit Card",
            "debit card" => "Debit Card",
            "net banking" => "Net Banking",

            _ => throw new ArgumentException(
                "Invalid refund method.")
        };
    }

    private static void ValidateCancellationId(
        int cancellationId)
    {
        if (cancellationId <= 0)
        {
            throw new ArgumentException(
                "Cancellation ID must be greater " +
                "than zero.");
        }
    }
}