using AutoMapper;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Booking;
using TravelBooking.Core.Interface;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository
        _bookingRepository;

    private readonly IScheduleRepository
        _scheduleRepository;

    private readonly IScheduleSeatRepository
        _scheduleSeatRepository;

    private readonly IUserRepository
        _userRepository;

    private readonly IBusOperatorRepository
        _busOperatorRepository;

    private readonly IMapper _mapper;

    public BookingService(
        IBookingRepository bookingRepository,
        IScheduleRepository scheduleRepository,
        IScheduleSeatRepository scheduleSeatRepository,
        IUserRepository userRepository,
        IBusOperatorRepository busOperatorRepository,
        IMapper mapper)
    {
        _bookingRepository = bookingRepository;

        _scheduleRepository =
            scheduleRepository;

        _scheduleSeatRepository =
            scheduleSeatRepository;

        _userRepository =
            userRepository;

        _busOperatorRepository =
            busOperatorRepository;

        _mapper = mapper;
    }

    public async Task<IEnumerable<BookingDto>>
        GetAllAsync()
    {
        var bookings =
            await _bookingRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<BookingDto>>(
            bookings);
    }

    public async Task<BookingDto?> GetByIdAsync(
        int bookingId)
    {
        ValidateBookingId(bookingId);

        var booking =
            await _bookingRepository.GetByIdAsync(
                bookingId);

        return booking is null
            ? null
            : _mapper.Map<BookingDto>(booking);
    }

    public async Task<IEnumerable<BookingDto>>
        GetMyBookingsAsync(int currentUserId)
    {
        await EnsureBookingUserAsync(
            currentUserId);

        var bookings =
            await _bookingRepository
                .GetByUserIdAsync(
                    currentUserId);

        return _mapper.Map<IEnumerable<BookingDto>>(
            bookings);
    }

    public async Task<BookingDto?>
        GetMyBookingByIdAsync(
            int currentUserId,
            int bookingId)
    {
        ValidateBookingId(bookingId);

        await EnsureBookingUserAsync(
            currentUserId);

        var booking =
            await _bookingRepository
                .GetByIdAndUserIdAsync(
                    bookingId,
                    currentUserId);

        return booking is null
            ? null
            : _mapper.Map<BookingDto>(booking);
    }

    public async Task<IEnumerable<BookingDto>>
        GetOperatorBookingsAsync(
            int currentUserId)
    {
        var busOperator =
            await GetActiveBusOperatorAsync(
                currentUserId);

        var bookings =
            await _bookingRepository
                .GetByOperatorIdAsync(
                    busOperator.OperatorId);

        return _mapper.Map<IEnumerable<BookingDto>>(
            bookings);
    }

    public async Task<BookingDto> CreateAsync(
        int currentUserId,
        CreateBookingDto dto)
    {
        // Customer and BusOperator can book tickets.
        await EnsureBookingUserAsync(
            currentUserId);

        var schedule =
            await _scheduleRepository.GetByIdAsync(
                dto.ScheduleId);

        if (schedule is null)
        {
            throw new KeyNotFoundException(
                $"Schedule with ID {dto.ScheduleId} " +
                "was not found.");
        }

        ValidateScheduleForBooking(schedule);

        var requestedSeatNumbers =
            dto.Seats
                .Select(seat =>
                    NormalizeSeatNumber(
                        seat.SeatNumber))
                .ToList();

        if (requestedSeatNumbers.Count !=
            requestedSeatNumbers
                .Distinct()
                .Count())
        {
            throw new InvalidOperationException(
                "The same seat cannot be selected " +
                "more than once.");
        }

        await using var transaction =
            await _bookingRepository
                .BeginTransactionAsync();

        try
        {
            var scheduleSeats =
                await _scheduleSeatRepository
                    .GetSelectedSeatsAsync(
                        schedule.ScheduleId,
                        schedule.BusId,
                        requestedSeatNumbers);

            if (scheduleSeats.Count !=
                requestedSeatNumbers.Count)
            {
                var foundSeatNumbers =
                    scheduleSeats
                        .Select(seat =>
                            seat.SeatNumber)
                        .ToHashSet(
                            StringComparer
                                .OrdinalIgnoreCase);

                var missingSeatNumbers =
                    requestedSeatNumbers
                        .Where(seatNumber =>
                            !foundSeatNumbers.Contains(
                                seatNumber))
                        .ToList();

                throw new KeyNotFoundException(
                    "The following seats were not found " +
                    "for the selected schedule: " +
                    string.Join(
                        ", ",
                        missingSeatNumbers));
            }

            var unavailableSeatNumbers =
                scheduleSeats
                    .Where(seat =>
                        !string.Equals(
                            seat.SeatStatus,
                            "Available",
                            StringComparison
                                .OrdinalIgnoreCase))
                    .Select(seat =>
                        seat.SeatNumber)
                    .ToList();

            if (unavailableSeatNumbers.Count > 0)
            {
                throw new InvalidOperationException(
                    "The following seats are not " +
                    "available: " +
                    string.Join(
                        ", ",
                        unavailableSeatNumbers));
            }

            var totalAmount =
                scheduleSeats.Sum(seat =>
                    seat.Fare);

            var booking = new Booking
            {
                UserId =
                    currentUserId,

                ScheduleId =
                    schedule.ScheduleId,

                BookingDate =
                    DateTime.UtcNow,

                // Payment has not been verified.
                BookingStatus =
                    "PaymentPending",

                TotalAmount =
                    totalAmount,

                NoOfSeats =
                    scheduleSeats.Count
            };

            await _bookingRepository.AddAsync(
                booking);

            // Save first to generate BookingId.
            await _bookingRepository
                .SaveChangesAsync();

            foreach (var requestedSeat in dto.Seats)
            {
                var normalizedSeatNumber =
                    NormalizeSeatNumber(
                        requestedSeat.SeatNumber);

                var scheduleSeat =
                    scheduleSeats.Single(seat =>
                        seat.SeatNumber.Equals(
                            normalizedSeatNumber,
                            StringComparison
                                .OrdinalIgnoreCase));

                var bookingSeat =
                    new BookingSeat
                    {
                        BookingId =
                            booking.BookingId,

                        ScheduleId =
                            schedule.ScheduleId,

                        BusId =
                            schedule.BusId,

                        SeatNumber =
                            scheduleSeat.SeatNumber,

                        PassengerName =
                            requestedSeat
                                .PassengerName
                                .Trim(),

                        Age =
                            requestedSeat.Age,

                        Gender =
                            requestedSeat
                                .Gender?
                                .Trim(),

                        Fare =
                            scheduleSeat.Fare
                    };

                await _bookingRepository
                    .AddBookingSeatAsync(
                        bookingSeat);

                // Payment is pending, so reserve the seat.
                scheduleSeat.SeatStatus =
                    "Reserved";

                await _scheduleSeatRepository
                    .UpdateAsync(
                        scheduleSeat);
            }

            await _bookingRepository
                .SaveChangesAsync();

            await transaction.CommitAsync();

            var createdBooking =
                await _bookingRepository
                    .GetByIdAsync(
                        booking.BookingId)
                ?? booking;

            return _mapper.Map<BookingDto>(
                createdBooking);
        }
        catch
        {
            await transaction.RollbackAsync();

            throw;
        }
    }

    public async Task<BookingDto> UpdateStatusAsync(
        int bookingId,
        UpdateBookingDto dto)
    {
        ValidateBookingId(bookingId);

        var booking =
            await _bookingRepository.GetByIdAsync(
                bookingId);

        if (booking is null)
        {
            throw new KeyNotFoundException(
                $"Booking with ID {bookingId} " +
                "was not found.");
        }

        if (string.Equals(
                booking.BookingStatus,
                "Cancelled",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "A cancelled booking cannot be updated.");
        }

        if (string.Equals(
                booking.BookingStatus,
                "PaymentPending",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "A payment-pending booking can be " +
                "confirmed only through the payment " +
                "verification endpoint.");
        }

        if (string.Equals(
                booking.BookingStatus,
                "PaymentFailed",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "A payment-failed booking cannot be " +
                "updated through the booking endpoint.");
        }

        var newStatus =
            NormalizeBookingStatus(
                dto.BookingStatus);

        if (newStatus == "Cancelled")
        {
            throw new InvalidOperationException(
                "Use the cancellation endpoint to cancel " +
                "a booking and release the seats.");
        }

        if (newStatus == "PaymentPending" ||
            newStatus == "PaymentFailed" ||
            newStatus == "Confirmed")
        {
            throw new InvalidOperationException(
                "Payment-related booking statuses can be " +
                "changed only through the payment endpoint.");
        }

        booking.BookingStatus =
            newStatus;

        await _bookingRepository.UpdateAsync(
            booking);

        await _bookingRepository
            .SaveChangesAsync();

        return _mapper.Map<BookingDto>(
            booking);
    }

    private async Task EnsureBookingUserAsync(
        int userId)
    {
        if (userId <= 0)
        {
            throw new UnauthorizedAccessException(
                "The authenticated user ID is invalid.");
        }

        var user =
            await _userRepository.GetByIdAsync(
                userId);

        if (user is null)
        {
            throw new KeyNotFoundException(
                "The authenticated user was not found.");
        }

        var canBook =
            user.RoleId == RoleIds.Passenger ||
            user.RoleId == RoleIds.BusOperator;

        if (!canBook)
        {
            throw new UnauthorizedAccessException(
                "Only Customers and Bus Operators " +
                "can book tickets.");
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

    private static void ValidateScheduleForBooking(
        Schedule schedule)
    {
        var validScheduleStatus =
            string.Equals(
                schedule.ScheduleStatus,
                "Scheduled",
                StringComparison.OrdinalIgnoreCase) ||
            string.Equals(
                schedule.ScheduleStatus,
                "Delayed",
                StringComparison.OrdinalIgnoreCase);

        if (!validScheduleStatus)
        {
            throw new InvalidOperationException(
                "The selected schedule is not " +
                "available for booking.");
        }

        if (schedule.DepartureDateTime <=
            DateTime.UtcNow)
        {
            throw new InvalidOperationException(
                "Bookings cannot be created for " +
                "a departed schedule.");
        }

        if (!string.Equals(
                schedule.Bus.Status,
                "Available",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The selected schedule's bus is " +
                "not currently available.");
        }
    }

    private static string NormalizeSeatNumber(
        string seatNumber)
    {
        if (string.IsNullOrWhiteSpace(
                seatNumber))
        {
            throw new ArgumentException(
                "Seat number is required.");
        }

        return seatNumber
            .Trim()
            .ToUpperInvariant();
    }

    private static string NormalizeBookingStatus(
        string status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            throw new ArgumentException(
                "Booking status is required.");
        }

        return status
            .Trim()
            .ToLowerInvariant()
            switch
        {
            "paymentpending" =>
                "PaymentPending",

            "paymentfailed" =>
                "PaymentFailed",

            "confirmed" =>
                "Confirmed",

            "completed" =>
                "Completed",

            "cancelled" =>
                "Cancelled",

            _ => throw new ArgumentException(
                "Invalid booking status.")
        };
    }

    private static void ValidateBookingId(
        int bookingId)
    {
        if (bookingId <= 0)
        {
            throw new ArgumentException(
                "Booking ID must be greater than zero.");
        }
    }
}