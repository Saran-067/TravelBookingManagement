using AutoMapper;
using TravelBooking.Core.DTO.Seat;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class SeatService : ISeatService
{
    private readonly ISeatRepository _seatRepository;

    private readonly IBusRepository _busRepository;

    private readonly IBusOperatorRepository
        _busOperatorRepository;

    private readonly IMapper _mapper;

    public SeatService(
        ISeatRepository seatRepository,
        IBusRepository busRepository,
        IBusOperatorRepository busOperatorRepository,
        IMapper mapper)
    {
        _seatRepository = seatRepository;
        _busRepository = busRepository;
        _busOperatorRepository =
            busOperatorRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SeatDto>>
        GetAllAsync()
    {
        var seats =
            await _seatRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<SeatDto>>(
            seats);
    }

    public async Task<IEnumerable<SeatDto>>
        GetByBusIdAsync(int busId)
    {
        ValidateBusId(busId);

        var bus =
            await _busRepository.GetByIdAsync(busId);

        if (bus is null)
        {
            throw new KeyNotFoundException(
                $"Bus with ID {busId} was not found.");
        }

        var seats =
            await _seatRepository.GetByBusIdAsync(
                busId);

        return _mapper.Map<IEnumerable<SeatDto>>(
            seats);
    }

    public async Task<SeatDto?> GetByIdAsync(
        int busId,
        string seatNumber)
    {
        ValidateBusId(busId);

        var normalizedSeatNumber =
            NormalizeSeatNumber(seatNumber);

        var seat =
            await _seatRepository.GetByIdAsync(
                busId,
                normalizedSeatNumber);

        return seat is null
            ? null
            : _mapper.Map<SeatDto>(seat);
    }

    public async Task<IEnumerable<SeatDto>>
        GetMyBusSeatsAsync(
            int currentUserId,
            int busId)
    {
        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        await GetOwnedBusAsync(
            busId,
            busOperator.OperatorId);

        var seats =
            await _seatRepository.GetByBusIdAsync(
                busId);

        return _mapper.Map<IEnumerable<SeatDto>>(
            seats);
    }

    public async Task<SeatDto> CreateAsync(
        int currentUserId,
        CreateSeatDto dto)
    {
        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        var bus =
            await GetOwnedBusAsync(
                dto.BusId,
                busOperator.OperatorId);

        var normalizedSeatNumber =
            NormalizeSeatNumber(dto.SeatNumber);

        var existingSeat =
            await _seatRepository.GetByIdAsync(
                dto.BusId,
                normalizedSeatNumber);

        if (existingSeat is not null)
        {
            throw new InvalidOperationException(
                $"Seat '{normalizedSeatNumber}' already " +
                $"exists for bus ID {dto.BusId}.");
        }

        var currentSeats =
            await _seatRepository.GetByBusIdAsync(
                bus.BusId);

        if (currentSeats.Count() >= bus.TotalSeat)
        {
            throw new InvalidOperationException(
                $"Bus ID {bus.BusId} already has its " +
                $"maximum number of {bus.TotalSeat} seats.");
        }

        var seat = _mapper.Map<Seat>(dto);

        seat.BusId = bus.BusId;

        seat.SeatNumber =
            normalizedSeatNumber;

        seat.SeatType =
            NormalizeSeatType(dto.SeatType);

        

        seat.Fare = dto.Fare;

        await _seatRepository.AddAsync(seat);
        await _seatRepository.SaveChangesAsync();

        return _mapper.Map<SeatDto>(seat);
    }

    public async Task<SeatDto> UpdateAsync(
        int currentUserId,
        int busId,
        string seatNumber,
        UpdateSeatDto dto)
    {
        ValidateBusId(busId);

        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        await GetOwnedBusAsync(
            busId,
            busOperator.OperatorId);

        var normalizedSeatNumber =
            NormalizeSeatNumber(seatNumber);

        var seat =
            await _seatRepository.GetByIdAsync(
                busId,
                normalizedSeatNumber);

        if (seat is null)
        {
            throw new KeyNotFoundException(
                $"Seat '{normalizedSeatNumber}' was not " +
                $"found for bus ID {busId}.");
        }

        var seatIsUsed =
            await _seatRepository
                .IsSeatUsedInBookingAsync(
                    busId,
                    normalizedSeatNumber);

        //if (seatIsUsed &&
        //    string.Equals(
        //        dto.SeatStatus,
        //        "Available",
        //        StringComparison.OrdinalIgnoreCase))
        //{
        //    throw new InvalidOperationException(
        //        "A seat used by a booking cannot be " +
        //        "changed to Available manually.");
        //}

        _mapper.Map(dto, seat);

        // Composite primary key cannot be changed.
        seat.BusId = busId;
        seat.SeatNumber =
            normalizedSeatNumber;

        seat.SeatType =
            NormalizeSeatType(dto.SeatType);

        

        seat.Fare = dto.Fare;

        await _seatRepository.UpdateAsync(seat);
        await _seatRepository.SaveChangesAsync();

        return _mapper.Map<SeatDto>(seat);
    }

    public async Task DeleteAsync(
        int currentUserId,
        int busId,
        string seatNumber)
    {
        ValidateBusId(busId);

        var busOperator =
            await GetBusOperatorAsync(
                currentUserId);

        await GetOwnedBusAsync(
            busId,
            busOperator.OperatorId);

        var normalizedSeatNumber =
            NormalizeSeatNumber(seatNumber);

        var seat =
            await _seatRepository.GetByIdAsync(
                busId,
                normalizedSeatNumber);

        if (seat is null)
        {
            throw new KeyNotFoundException(
                $"Seat '{normalizedSeatNumber}' was not " +
                $"found for bus ID {busId}.");
        }

        var seatIsUsed =
            await _seatRepository
                .IsSeatUsedInBookingAsync(
                    busId,
                    normalizedSeatNumber);

        if (seatIsUsed)
        {
            throw new InvalidOperationException(
                "This seat cannot be deleted because " +
                "it is used by one or more bookings.");
        }

        await _seatRepository.DeleteAsync(
            busId,
            normalizedSeatNumber);

        await _seatRepository.SaveChangesAsync();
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
        ValidateBusId(busId);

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
                "You cannot manage seats belonging to " +
                "another Bus Operator's bus.");
        }

        return bus;
    }

    private static string NormalizeSeatNumber(
        string seatNumber)
    {
        if (string.IsNullOrWhiteSpace(seatNumber))
        {
            throw new ArgumentException(
                "Seat number is required.");
        }

        return seatNumber
            .Trim()
            .ToUpperInvariant();
    }

    private static string? NormalizeSeatType(
        string? seatType)
    {
        if (string.IsNullOrWhiteSpace(seatType))
        {
            return null;
        }

        return seatType.Trim().ToLowerInvariant()
            switch
        {
            "seater" => "Seater",
            "sleeper" => "Sleeper",
            "semi sleeper" => "Semi Sleeper",
            "upper" => "Upper",
            "lower" => "Lower",

            _ => throw new ArgumentException(
                "Invalid seat type.")
        };
    }

    private static string NormalizeSeatStatus(
        string seatStatus)
    {
        return seatStatus.Trim().ToLowerInvariant()
            switch
        {
            "available" => "Available",
            "booked" => "Booked",
            "reserved" => "Reserved",
            "blocked" => "Blocked",
            "unavailable" => "Unavailable",

            _ => throw new ArgumentException(
                "Invalid seat status.")
        };
    }

    private static void ValidateBusId(int busId)
    {
        if (busId <= 0)
        {
            throw new ArgumentException(
                "Bus ID must be greater than zero.");
        }
    }
}