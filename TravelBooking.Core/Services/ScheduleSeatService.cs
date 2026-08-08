using AutoMapper;
using TravelBooking.Core.DTO.ScheduleSeats;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class ScheduleSeatService
    : IScheduleSeatService
{
    private readonly IScheduleSeatRepository
        _scheduleSeatRepository;

    private readonly IScheduleRepository
        _scheduleRepository;

    private readonly ISeatRepository
        _seatRepository;

    private readonly IBusOperatorRepository
        _busOperatorRepository;

    private readonly IMapper _mapper;

    public ScheduleSeatService(
        IScheduleSeatRepository
            scheduleSeatRepository,
        IScheduleRepository scheduleRepository,
        ISeatRepository seatRepository,
        IBusOperatorRepository
            busOperatorRepository,
        IMapper mapper)
    {
        _scheduleSeatRepository =
            scheduleSeatRepository;

        _scheduleRepository =
            scheduleRepository;

        _seatRepository =
            seatRepository;

        _busOperatorRepository =
            busOperatorRepository;

        _mapper = mapper;
    }

    public async Task<IEnumerable<ScheduleSeatDto>>
        GetAllAsync()
    {
        var scheduleSeats =
            await _scheduleSeatRepository
                .GetAllAsync();

        return _mapper.Map<
            IEnumerable<ScheduleSeatDto>>(
                scheduleSeats);
    }

    public async Task<IEnumerable<ScheduleSeatDto>>
        GetByScheduleIdAsync(
            int scheduleId)
    {
        ValidateScheduleId(scheduleId);

        var schedule =
            await _scheduleRepository.GetByIdAsync(
                scheduleId);

        if (schedule is null)
        {
            throw new KeyNotFoundException(
                $"Schedule with ID {scheduleId} " +
                "was not found.");
        }

        var scheduleSeats =
            await _scheduleSeatRepository
                .GetByScheduleIdAsync(
                    scheduleId);

        return _mapper.Map<
            IEnumerable<ScheduleSeatDto>>(
                scheduleSeats);
    }

    public async Task<IEnumerable<ScheduleSeatDto>>
        GetAvailableByScheduleIdAsync(
            int scheduleId)
    {
        ValidateScheduleId(scheduleId);

        var schedule =
            await _scheduleRepository.GetByIdAsync(
                scheduleId);

        if (schedule is null)
        {
            throw new KeyNotFoundException(
                $"Schedule with ID {scheduleId} " +
                "was not found.");
        }

        var scheduleSeats =
            await _scheduleSeatRepository
                .GetAvailableByScheduleIdAsync(
                    scheduleId);

        return _mapper.Map<
            IEnumerable<ScheduleSeatDto>>(
                scheduleSeats);
    }

    public async Task<ScheduleSeatDto?> GetByIdAsync(
        int scheduleId,
        int busId,
        string seatNumber)
    {
        ValidateScheduleId(scheduleId);
        ValidateBusId(busId);

        var normalizedSeatNumber =
            NormalizeSeatNumber(seatNumber);

        var scheduleSeat =
            await _scheduleSeatRepository
                .GetByIdAsync(
                    scheduleId,
                    busId,
                    normalizedSeatNumber);

        return scheduleSeat is null
            ? null
            : _mapper.Map<ScheduleSeatDto>(
                scheduleSeat);
    }

    public async Task<IEnumerable<ScheduleSeatDto>>
        GetMyScheduleSeatsAsync(
            int currentUserId,
            int scheduleId)
    {
        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        var schedule =
            await GetOwnedScheduleAsync(
                scheduleId,
                busOperator.OperatorId);

        var scheduleSeats =
            await _scheduleSeatRepository
                .GetByScheduleIdAsync(
                    schedule.ScheduleId);

        return _mapper.Map<
            IEnumerable<ScheduleSeatDto>>(
                scheduleSeats);
    }

    public async Task<ScheduleSeatDto> CreateAsync(
        int currentUserId,
        CreateScheduleSeatDto dto)
    {
        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        var schedule =
            await GetOwnedScheduleAsync(
                dto.ScheduleId,
                busOperator.OperatorId);

        if (schedule.BusId != dto.BusId)
        {
            throw new InvalidOperationException(
                "The supplied Bus ID does not match " +
                "the bus assigned to this schedule.");
        }

        var normalizedSeatNumber =
            NormalizeSeatNumber(
                dto.SeatNumber);

        var masterSeat =
            await _seatRepository.GetByIdAsync(
                dto.BusId,
                normalizedSeatNumber);

        if (masterSeat is null)
        {
            throw new KeyNotFoundException(
                $"Seat '{normalizedSeatNumber}' does " +
                $"not exist for bus ID {dto.BusId}.");
        }

        var existingScheduleSeat =
            await _scheduleSeatRepository
                .GetByIdAsync(
                    dto.ScheduleId,
                    dto.BusId,
                    normalizedSeatNumber);

        if (existingScheduleSeat is not null)
        {
            throw new InvalidOperationException(
                $"Seat '{normalizedSeatNumber}' already " +
                "exists for the selected schedule.");
        }

        var scheduleSeat =
            _mapper.Map<ScheduleSeat>(dto);

        scheduleSeat.ScheduleId =
            schedule.ScheduleId;

        scheduleSeat.BusId =
            schedule.BusId;

        scheduleSeat.SeatNumber =
            normalizedSeatNumber;

        scheduleSeat.SeatStatus =
            string.IsNullOrWhiteSpace(
                dto.SeatStatus)
                ? "Available"
                : NormalizeStatus(
                    dto.SeatStatus);

        scheduleSeat.Fare =
            dto.Fare;

        await _scheduleSeatRepository.AddAsync(
            scheduleSeat);

        await _scheduleSeatRepository
            .SaveChangesAsync();

        return _mapper.Map<ScheduleSeatDto>(
            scheduleSeat);
    }

    public async Task<IEnumerable<ScheduleSeatDto>>
        CreateFromBusSeatsAsync(
            int currentUserId,
            int scheduleId)
    {
        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        var schedule =
            await GetOwnedScheduleAsync(
                scheduleId,
                busOperator.OperatorId);

        var masterSeats =
            await _seatRepository.GetByBusIdAsync(
                schedule.BusId);

        var masterSeatList =
            masterSeats.ToList();

        if (masterSeatList.Count == 0)
        {
            throw new InvalidOperationException(
                "The scheduled bus does not have any " +
                "master seat records.");
        }

        var existingScheduleSeats =
            await _scheduleSeatRepository
                .GetByScheduleIdAsync(
                    scheduleId);

        var existingSeatNumbers =
            existingScheduleSeats
                .Select(seat =>
                    seat.SeatNumber)
                .ToHashSet(
                    StringComparer.OrdinalIgnoreCase);

        var newScheduleSeats =
            masterSeatList
                .Where(seat =>
                    !existingSeatNumbers.Contains(
                        seat.SeatNumber))
                .Select(seat =>
                    new ScheduleSeat
                    {
                        ScheduleId =
                            schedule.ScheduleId,

                        BusId =
                            schedule.BusId,

                        SeatNumber =
                            NormalizeSeatNumber(
                                seat.SeatNumber),

                        SeatStatus =
                            "Available",

                        Fare =
                            seat.Fare
                    })
                .ToList();

        if (newScheduleSeats.Count == 0)
        {
            throw new InvalidOperationException(
                "All bus seats already exist for this " +
                "schedule.");
        }

        await _scheduleSeatRepository.AddRangeAsync(
            newScheduleSeats);

        await _scheduleSeatRepository
            .SaveChangesAsync();

        return _mapper.Map<
            IEnumerable<ScheduleSeatDto>>(
                newScheduleSeats);
    }

    public async Task<ScheduleSeatDto> UpdateAsync(
        int currentUserId,
        int scheduleId,
        int busId,
        string seatNumber,
        UpdateScheduleSeatDto dto)
    {
        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        var schedule =
            await GetOwnedScheduleAsync(
                scheduleId,
                busOperator.OperatorId);

        if (schedule.BusId != busId)
        {
            throw new InvalidOperationException(
                "The supplied Bus ID does not match " +
                "the schedule's bus.");
        }

        var normalizedSeatNumber =
            NormalizeSeatNumber(
                seatNumber);

        var scheduleSeat =
            await _scheduleSeatRepository
                .GetByIdAsync(
                    scheduleId,
                    busId,
                    normalizedSeatNumber);

        if (scheduleSeat is null)
        {
            throw new KeyNotFoundException(
                $"Schedule seat '{normalizedSeatNumber}' " +
                "was not found.");
        }

        var hasBookings =
            await _scheduleSeatRepository
                .HasBookingsAsync(
                    scheduleId,
                    busId,
                    normalizedSeatNumber);

        var newStatus =
            string.IsNullOrWhiteSpace(
                dto.SeatStatus)
                ? scheduleSeat.SeatStatus
                : NormalizeStatus(
                    dto.SeatStatus);

        if (hasBookings &&
            string.Equals(
                newStatus,
                "Available",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "A booked schedule seat cannot be " +
                "changed to Available manually.");
        }

        scheduleSeat.SeatStatus =
            newStatus;

        scheduleSeat.Fare =
            dto.Fare;

        await _scheduleSeatRepository.UpdateAsync(
            scheduleSeat);

        await _scheduleSeatRepository
            .SaveChangesAsync();

        return _mapper.Map<ScheduleSeatDto>(
            scheduleSeat);
    }

    public async Task DeleteAsync(
        int currentUserId,
        int scheduleId,
        int busId,
        string seatNumber)
    {
        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        var schedule =
            await GetOwnedScheduleAsync(
                scheduleId,
                busOperator.OperatorId);

        if (schedule.BusId != busId)
        {
            throw new InvalidOperationException(
                "The supplied Bus ID does not match " +
                "the schedule's bus.");
        }

        var normalizedSeatNumber =
            NormalizeSeatNumber(
                seatNumber);

        var scheduleSeat =
            await _scheduleSeatRepository
                .GetByIdAsync(
                    scheduleId,
                    busId,
                    normalizedSeatNumber);

        if (scheduleSeat is null)
        {
            throw new KeyNotFoundException(
                $"Schedule seat '{normalizedSeatNumber}' " +
                "was not found.");
        }

        var hasBookings =
            await _scheduleSeatRepository
                .HasBookingsAsync(
                    scheduleId,
                    busId,
                    normalizedSeatNumber);

        if (hasBookings)
        {
            throw new InvalidOperationException(
                "This schedule seat cannot be deleted " +
                "because it is used by a booking.");
        }

        await _scheduleSeatRepository.DeleteAsync(
            scheduleId,
            busId,
            normalizedSeatNumber);

        await _scheduleSeatRepository
            .SaveChangesAsync();
    }

    private async Task<BusOperator>
        GetBusOperatorAsync(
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

    private async Task<Schedule>
        GetOwnedScheduleAsync(
            int scheduleId,
            int operatorId)
    {
        ValidateScheduleId(scheduleId);

        var schedule =
            await _scheduleRepository.GetByIdAsync(
                scheduleId);

        if (schedule is null)
        {
            throw new KeyNotFoundException(
                $"Schedule with ID {scheduleId} " +
                "was not found.");
        }

        if (schedule.Bus.OperatorId !=
            operatorId)
        {
            throw new UnauthorizedAccessException(
                "You cannot manage schedule seats for " +
                "another Bus Operator's schedule.");
        }

        return schedule;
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

    private static string NormalizeStatus(
        string status)
    {
        return status
            .Trim()
            .ToLowerInvariant()
            switch
        {
            "available" => "Available",
            "booked" => "Booked",
            "reserved" => "Reserved",
            "blocked" => "Blocked",
            "unavailable" => "Unavailable",

            _ => throw new ArgumentException(
                "Invalid schedule seat status.")
        };
    }

    private static void ValidateScheduleId(
        int scheduleId)
    {
        if (scheduleId <= 0)
        {
            throw new ArgumentException(
                "Schedule ID must be greater than zero.");
        }
    }

    private static void ValidateBusId(
        int busId)
    {
        if (busId <= 0)
        {
            throw new ArgumentException(
                "Bus ID must be greater than zero.");
        }
    }
}