using AutoMapper;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Payment;
using TravelBooking.Core.Interface;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository
        _paymentRepository;

    private readonly IBookingRepository
        _bookingRepository;

    private readonly IScheduleSeatRepository
        _scheduleSeatRepository;

    private readonly IUserRepository
        _userRepository;

    private readonly IBusOperatorRepository
        _busOperatorRepository;

    private readonly IMapper _mapper;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IBookingRepository bookingRepository,
        IScheduleSeatRepository scheduleSeatRepository,
        IUserRepository userRepository,
        IBusOperatorRepository busOperatorRepository,
        IMapper mapper)
    {
        _paymentRepository =
            paymentRepository;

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

    public async Task<IEnumerable<PaymentDto>>
        GetAllAsync()
    {
        var payments =
            await _paymentRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<PaymentDto>>(
            payments);
    }

    public async Task<PaymentDto?> GetByIdAsync(
        int paymentId)
    {
        ValidatePaymentId(paymentId);

        var payment =
            await _paymentRepository.GetByIdAsync(
                paymentId);

        return payment is null
            ? null
            : _mapper.Map<PaymentDto>(payment);
    }

    public async Task<IEnumerable<PaymentDto>>
        GetMyPaymentsAsync(
            int currentUserId)
    {
        await EnsurePaymentUserAsync(
            currentUserId);

        var payments =
            await _paymentRepository
                .GetByUserIdAsync(
                    currentUserId);

        return _mapper.Map<IEnumerable<PaymentDto>>(
            payments);
    }

    public async Task<IEnumerable<PaymentDto>>
        GetOperatorPaymentsAsync(
            int currentUserId)
    {
        var busOperator =
            await GetActiveBusOperatorAsync(
                currentUserId);

        var payments =
            await _paymentRepository
                .GetByOperatorIdAsync(
                    busOperator.OperatorId);

        return _mapper.Map<IEnumerable<PaymentDto>>(
            payments);
    }

    public async Task<PaymentDto> CreateAsync(
        int currentUserId,
        CreatePaymentDto dto)
    {
        await EnsurePaymentUserAsync(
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
                "PaymentPending",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Payment can be created only for a " +
                "payment-pending booking.");
        }

        var existingPayment =
            await _paymentRepository
                .GetByBookingIdAsync(
                    booking.BookingId);

        if (existingPayment is not null)
        {
            throw new InvalidOperationException(
                "A payment record already exists for " +
                "this booking.");
        }

        var txnId = string.IsNullOrWhiteSpace(dto.TransactionId)
            ? $"AUTO_{Guid.NewGuid().ToString("N")[..10].ToUpper()}"
            : dto.TransactionId.Trim();

        await using var transaction =
            await _paymentRepository
                .BeginTransactionAsync();

        try
        {
            // Automatic payment approval upon creation
            var payment = new Payment
            {
                BookingId = booking.BookingId,
                Amount = booking.TotalAmount,
                PaymentMethod = NormalizePaymentMethod(dto.PaymentMethod),
                TransactionId = txnId,
                PaymentStatus = "Success",
                PaymentDate = DateTime.UtcNow
            };

            await _paymentRepository.AddAsync(payment);

            // Automatically transition Booking to Confirmed
            booking.BookingStatus = "Confirmed";
            await _bookingRepository.UpdateAsync(booking);

            // Automatically transition ScheduleSeats from Reserved to Booked
            foreach (var bookingSeat in booking.BookingSeats)
            {
                var scheduleSeat = await _scheduleSeatRepository.GetByIdAsync(
                    bookingSeat.ScheduleId,
                    bookingSeat.BusId,
                    bookingSeat.SeatNumber);

                if (scheduleSeat is not null)
                {
                    scheduleSeat.SeatStatus = "Booked";
                    await _scheduleSeatRepository.UpdateAsync(scheduleSeat);
                }
            }

            await _paymentRepository.SaveChangesAsync();
            if (transaction != null)
            {
                await transaction.CommitAsync();
            }

            return _mapper.Map<PaymentDto>(payment);
        }
        catch
        {
            if (transaction != null)
            {
                await transaction.RollbackAsync();
            }
            throw;
        }
    }

    public async Task<PaymentDto> UpdateStatusAsync(
        int currentUserId,
        int paymentId,
        UpdatePaymentStatusDto dto)
    {
        ValidatePaymentId(paymentId);

        var busOperator =
            await GetActiveBusOperatorAsync(
                currentUserId);

        var payment =
            await _paymentRepository.GetByIdAsync(
                paymentId);

        if (payment is null)
        {
            throw new KeyNotFoundException(
                $"Payment with ID {paymentId} " +
                "was not found.");
        }

        var booking = payment.Booking;

        if (booking.Schedule.Bus.OperatorId !=
            busOperator.OperatorId)
        {
            throw new UnauthorizedAccessException(
                "You cannot update payment status for " +
                "another Bus Operator's booking.");
        }

        if (!string.Equals(
                payment.PaymentStatus,
                "Pending",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Only a pending payment can be updated.");
        }

        if (!string.Equals(
                booking.BookingStatus,
                "PaymentPending",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The booking is not waiting for payment " +
                "verification.");
        }

        var newPaymentStatus =
            NormalizePaymentStatus(
                dto.PaymentStatus);

        await using var transaction =
            await _paymentRepository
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

                if (newPaymentStatus == "Success")
                {
                    if (!string.Equals(
                            scheduleSeat.SeatStatus,
                            "Reserved",
                            StringComparison
                                .OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            $"Seat " +
                            $"'{scheduleSeat.SeatNumber}' " +
                            "is no longer reserved for " +
                            "this booking.");
                    }

                    scheduleSeat.SeatStatus =
                        "Booked";
                }
                else
                {
                    scheduleSeat.SeatStatus =
                        "Available";
                }

                await _scheduleSeatRepository
                    .UpdateAsync(scheduleSeat);
            }

            payment.PaymentStatus =
                newPaymentStatus;

            payment.TransactionId =
                string.IsNullOrWhiteSpace(
                    dto.TransactionId)
                    ? payment.TransactionId
                    : dto.TransactionId.Trim();

            payment.PaymentDate =
                DateTime.UtcNow;

            booking.BookingStatus =
                newPaymentStatus == "Success"
                    ? "Confirmed"
                    : "PaymentFailed";

            await _paymentRepository.UpdateAsync(
                payment);

            await _bookingRepository.UpdateAsync(
                booking);

            /*
             * PaymentRepository, BookingRepository,
             * and ScheduleSeatRepository use the same
             * scoped ApplicationDbContext.
             */
            await _paymentRepository
                .SaveChangesAsync();

            await transaction.CommitAsync();

            return _mapper.Map<PaymentDto>(
                payment);
        }
        catch
        {
            await transaction.RollbackAsync();

            throw;
        }
    }

    private async Task EnsurePaymentUserAsync(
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

        var canUsePayments =
            user.RoleId == RoleIds.Passenger ||
            user.RoleId == RoleIds.BusOperator;

        if (!canUsePayments)
        {
            throw new UnauthorizedAccessException(
                "Only Customers and Bus Operators can " +
                "create and view personal payments.");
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

    private static string NormalizePaymentMethod(
        string paymentMethod)
    {
        if (string.IsNullOrWhiteSpace(paymentMethod))
        {
            throw new ArgumentException(
                "Payment method is required.");
        }

        return paymentMethod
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
                "Invalid payment method.")
        };
    }

    private static string NormalizePaymentStatus(
        string paymentStatus)
    {
        if (string.IsNullOrWhiteSpace(paymentStatus))
        {
            throw new ArgumentException(
                "Payment status is required.");
        }

        return paymentStatus
            .Trim()
            .ToLowerInvariant()
            switch
        {
            "success" => "Success",
            "failed" => "Failed",

            _ => throw new ArgumentException(
                "Invalid payment status.")
        };
    }

    private static void ValidatePaymentId(
        int paymentId)
    {
        if (paymentId <= 0)
        {
            throw new ArgumentException(
                "Payment ID must be greater than zero.");
        }
    }
}