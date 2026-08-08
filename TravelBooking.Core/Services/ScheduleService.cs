using AutoMapper;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO.Schedule;
using TravelBooking.Core.Interface;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class ScheduleService : IScheduleService
{
    private readonly IScheduleRepository
        _scheduleRepository;

    private readonly IBusOperatorRepository
        _busOperatorRepository;

    private readonly IBusRepository
        _busRepository;

    private readonly IRoutesRepository
        _routesRepository;

    private readonly IUserRepository
        _userRepository;

    private readonly IMapper _mapper;

    public ScheduleService(
        IScheduleRepository scheduleRepository,
        IBusOperatorRepository busOperatorRepository,
        IBusRepository busRepository,
        IRoutesRepository routesRepository,
        IUserRepository userRepository,
        IMapper mapper)
    {
        _scheduleRepository = scheduleRepository;

        _busOperatorRepository =
            busOperatorRepository;

        _busRepository = busRepository;

        _routesRepository = routesRepository;

        _userRepository = userRepository;

        _mapper = mapper;
    }

    public async Task<IEnumerable<ScheduleDto>>
        GetAllAsync()
    {
        var schedules =
            await _scheduleRepository.GetAllAsync();

        return _mapper.Map<
            IEnumerable<ScheduleDto>>(schedules);
    }

    public async Task<ScheduleDto?> GetByIdAsync(
        int scheduleId)
    {
        ValidateScheduleId(scheduleId);

        var schedule =
            await _scheduleRepository.GetByIdAsync(
                scheduleId);

        return schedule is null
            ? null
            : _mapper.Map<ScheduleDto>(schedule);
    }

    public async Task<IEnumerable<ScheduleDto>>
        GetMySchedulesAsync(int currentUserId)
    {
        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        var schedules =
            await _scheduleRepository
                .GetByOperatorIdAsync(
                    busOperator.OperatorId);

        return _mapper.Map<
            IEnumerable<ScheduleDto>>(schedules);
    }

    public async Task<ScheduleDto> CreateAsync(
        int currentUserId,
        CreateScheduleDto dto)
    {
        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        var bus =
            await GetOwnedBusAsync(
                dto.BusId,
                busOperator.OperatorId);

        await EnsureRouteExistsAsync(
            dto.RouteId);

        await EnsureDriverExistsAsync(
            dto.DriverId);

        await EnsureNoConflictsAsync(
            dto.BusId,
            dto.DriverId,
            dto.DepartureDateTime,
            dto.ArrivalDateTime);

        var schedule =
            _mapper.Map<Schedule>(dto);

        schedule.BusId = bus.BusId;
        schedule.RouteId = dto.RouteId;
        schedule.DriverId = dto.DriverId;

        schedule.DepartureDateTime =
            dto.DepartureDateTime;

        schedule.ArrivalDateTime =
            dto.ArrivalDateTime;

        schedule.ScheduleStatus =
            string.IsNullOrWhiteSpace(
                dto.ScheduleStatus)
                ? "Scheduled"
                : NormalizeStatus(
                    dto.ScheduleStatus);

        await _scheduleRepository.AddAsync(
            schedule);

        await _scheduleRepository
            .SaveChangesAsync();

        var createdSchedule =
            await _scheduleRepository.GetByIdAsync(
                schedule.ScheduleId)
            ?? schedule;

        return _mapper.Map<ScheduleDto>(
            createdSchedule);
    }

    public async Task<ScheduleDto> UpdateAsync(
        int currentUserId,
        int scheduleId,
        UpdateScheduleDto dto)
    {
        ValidateScheduleId(scheduleId);

        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        var schedule =
            await _scheduleRepository.GetByIdAsync(
                scheduleId);

        if (schedule is null)
        {
            throw new KeyNotFoundException(
                $"Schedule with ID {scheduleId} " +
                "was not found.");
        }

        EnsureScheduleOwnership(
            schedule,
            busOperator.OperatorId);

        var newBus =
            await GetOwnedBusAsync(
                dto.BusId,
                busOperator.OperatorId);

        await EnsureRouteExistsAsync(
            dto.RouteId);

        await EnsureDriverExistsAsync(
            dto.DriverId);

        await EnsureNoConflictsAsync(
            dto.BusId,
            dto.DriverId,
            dto.DepartureDateTime,
            dto.ArrivalDateTime,
            scheduleId);

        _mapper.Map(dto, schedule);

        schedule.BusId = newBus.BusId;
        schedule.RouteId = dto.RouteId;
        schedule.DriverId = dto.DriverId;

        schedule.DepartureDateTime =
            dto.DepartureDateTime;

        schedule.ArrivalDateTime =
            dto.ArrivalDateTime;

        schedule.ScheduleStatus =
            string.IsNullOrWhiteSpace(
                dto.ScheduleStatus)
                ? schedule.ScheduleStatus ??
                    "Scheduled"
                : NormalizeStatus(
                    dto.ScheduleStatus);

        await _scheduleRepository.UpdateAsync(
            schedule);

        await _scheduleRepository
            .SaveChangesAsync();

        var updatedSchedule =
            await _scheduleRepository.GetByIdAsync(
                scheduleId)
            ?? schedule;

        return _mapper.Map<ScheduleDto>(
            updatedSchedule);
    }

    public async Task DeleteAsync(
        int currentUserId,
        int scheduleId)
    {
        ValidateScheduleId(scheduleId);

        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        var schedule =
            await _scheduleRepository.GetByIdAsync(
                scheduleId);

        if (schedule is null)
        {
            throw new KeyNotFoundException(
                $"Schedule with ID {scheduleId} " +
                "was not found.");
        }

        EnsureScheduleOwnership(
            schedule,
            busOperator.OperatorId);

        await _scheduleRepository.DeleteAsync(
            scheduleId);

        await _scheduleRepository
            .SaveChangesAsync();
    }

    private async Task<BusOperator>
        GetBusOperatorAsync(int currentUserId)
    {
        if (currentUserId <= 0)
        {
            throw new UnauthorizedAccessException(
                "The authenticated user ID is invalid.");
        }

        var busOperator =
            await _busOperatorRepository
                .GetByUserIdAsync(currentUserId);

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
                "The Bus Operator profile is not active.");
        }

        return busOperator;
    }

    private async Task<Bus> GetOwnedBusAsync(
        int busId,
        int operatorId)
    {
        var bus =
            await _busRepository.GetByIdAsync(
                busId);

        if (bus is null)
        {
            throw new KeyNotFoundException(
                $"Bus with ID {busId} was not found.");
        }

        if (bus.OperatorId != operatorId)
        {
            throw new UnauthorizedAccessException(
                "You cannot create or update a schedule " +
                "for another Bus Operator's bus.");
        }

        return bus;
    }

    private async Task EnsureRouteExistsAsync(
        int routeId)
    {
        var route =
            await _routesRepository.GetByIdAsync(
                routeId);

        if (route is null)
        {
            throw new KeyNotFoundException(
                $"Route with ID {routeId} was not found.");
        }

        if (!string.Equals(
                route.Status,
                "Active",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The selected route is not active.");
        }
    }

    private async Task EnsureDriverExistsAsync(
        int driverId)
    {
        var driver =
            await _userRepository.GetByIdAsync(
                driverId);

        if (driver is null)
        {
            throw new KeyNotFoundException(
                $"Driver with ID {driverId} was not found.");
        }

        if (driver.RoleId != RoleIds.Driver)
        {
            throw new InvalidOperationException(
                $"User with ID {driverId} is not a Driver.");
        }

        if (!driver.IsActive)
        {
            throw new InvalidOperationException(
                "The selected Driver is inactive.");
        }
    }

    private async Task EnsureNoConflictsAsync(
        int busId,
        int driverId,
        DateTime departureDateTime,
        DateTime arrivalDateTime,
        int? excludeScheduleId = null)
    {
        var busConflict =
            await _scheduleRepository
                .HasBusConflictAsync(
                    busId,
                    departureDateTime,
                    arrivalDateTime,
                    excludeScheduleId);

        if (busConflict)
        {
            throw new InvalidOperationException(
                "The selected bus already has an " +
                "overlapping schedule.");
        }

        var driverConflict =
            await _scheduleRepository
                .HasDriverConflictAsync(
                    driverId,
                    departureDateTime,
                    arrivalDateTime,
                    excludeScheduleId);

        if (driverConflict)
        {
            throw new InvalidOperationException(
                "The selected Driver already has an " +
                "overlapping schedule.");
        }
    }

    private static void EnsureScheduleOwnership(
        Schedule schedule,
        int operatorId)
    {
        if (schedule.Bus.OperatorId != operatorId)
        {
            throw new UnauthorizedAccessException(
                "You cannot manage another Bus " +
                "Operator's schedule.");
        }
    }

    private static string NormalizeStatus(
        string status)
    {
        return status.Trim().ToLowerInvariant()
            switch
        {
            "scheduled" => "Scheduled",
            "completed" => "Completed",
            "cancelled" => "Cancelled",
            "delayed" => "Delayed",

            _ => throw new ArgumentException(
                "Invalid schedule status.")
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
}