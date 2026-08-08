using AutoMapper;
using TravelBooking.Core.DTO.Bus;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class BusService : IBusService
{
    private readonly IBusRepository _busRepository;

    private readonly IBusOperatorRepository
        _busOperatorRepository;

    private readonly IBusTypeRepository
        _busTypeRepository;

    private readonly IMapper _mapper;

    public BusService(
        IBusRepository busRepository,
        IBusOperatorRepository busOperatorRepository,
        IBusTypeRepository busTypeRepository,
        IMapper mapper)
    {
        _busRepository = busRepository;

        _busOperatorRepository =
            busOperatorRepository;

        _busTypeRepository =
            busTypeRepository;

        _mapper = mapper;
    }

    public async Task<IEnumerable<BusDto>>
        GetAllAsync()
    {
        var buses =
            await _busRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<BusDto>>(
            buses);
    }

    public async Task<IEnumerable<BusDto>>
        GetMyBusesAsync(int currentUserId)
    {
        var busOperator =
            await GetOperatorByUserIdAsync(
                currentUserId);

        var buses =
            await _busRepository
                .GetByOperatorIdAsync(
                    busOperator.OperatorId);

        return _mapper.Map<IEnumerable<BusDto>>(
            buses);
    }

    public async Task<BusDto?> GetByIdAsync(
        int busId)
    {
        ValidateBusId(busId);

        var bus =
            await _busRepository.GetByIdAsync(busId);

        return bus is null
            ? null
            : _mapper.Map<BusDto>(bus);
    }

    public async Task<BusDto> GetMyBusByIdAsync(
        int currentUserId,
        int busId)
    {
        ValidateBusId(busId);

        var busOperator =
            await GetOperatorByUserIdAsync(
                currentUserId);

        var bus =
            await _busRepository.GetByIdAsync(busId);

        if (bus is null)
        {
            throw new KeyNotFoundException(
                $"Bus with ID {busId} was not found.");
        }

        EnsureBusOwnership(
            bus,
            busOperator.OperatorId);

        return _mapper.Map<BusDto>(bus);
    }

    public async Task<BusDto> CreateAsync(
        int currentUserId,
        CreateBusDto dto)
    {
        var busOperator =
            await GetOperatorByUserIdAsync(
                currentUserId);

        await EnsureBusTypeExistsAsync(
            dto.BusTypeId);

        var registrationNumber =
            NormalizeRegistrationNumber(
                dto.RegistrationNumber);

        var existingBus =
            await _busRepository
                .GetByRegistrationNumberAsync(
                    registrationNumber);

        if (existingBus is not null)
        {
            throw new InvalidOperationException(
                $"A bus with registration number " +
                $"'{registrationNumber}' already exists.");
        }

        var bus = _mapper.Map<Bus>(dto);

        // Never trust dto.OperatorId.
        // Operator is determined from the JWT UserId.
        bus.OperatorId =
            busOperator.OperatorId;

        bus.BusTypeId = dto.BusTypeId;

        bus.RegistrationNumber =
            registrationNumber;

        bus.TotalSeat = dto.TotalSeat;

        bus.Status =
            string.IsNullOrWhiteSpace(dto.Status)
                ? "Available"
                : NormalizeStatus(dto.Status);

        await _busRepository.AddAsync(bus);
        await _busRepository.SaveChangesAsync();

        var createdBus =
            await _busRepository.GetByIdAsync(
                bus.BusId)
            ?? bus;

        return _mapper.Map<BusDto>(createdBus);
    }

    public async Task<BusDto> UpdateAsync(
        int currentUserId,
        int busId,
        UpdateBusDto dto)
    {
        ValidateBusId(busId);

        var busOperator =
            await GetOperatorByUserIdAsync(
                currentUserId);

        var bus =
            await _busRepository.GetByIdAsync(busId);

        if (bus is null)
        {
            throw new KeyNotFoundException(
                $"Bus with ID {busId} was not found.");
        }

        EnsureBusOwnership(
            bus,
            busOperator.OperatorId);

        await EnsureBusTypeExistsAsync(
            dto.BusTypeId);

        var registrationNumber =
            NormalizeRegistrationNumber(
                dto.RegistrationNumber);

        var registrationOwner =
            await _busRepository
                .GetByRegistrationNumberAsync(
                    registrationNumber);

        if (registrationOwner is not null &&
            registrationOwner.BusId != busId)
        {
            throw new InvalidOperationException(
                $"Another bus already uses registration " +
                $"number '{registrationNumber}'.");
        }

        var existingOperatorId =
            bus.OperatorId;

        _mapper.Map(dto, bus);

        // Ownership cannot be changed.
        bus.OperatorId =
            existingOperatorId;

        bus.BusTypeId = dto.BusTypeId;

        bus.RegistrationNumber =
            registrationNumber;

        bus.TotalSeat = dto.TotalSeat;

        bus.Status =
            string.IsNullOrWhiteSpace(dto.Status)
                ? bus.Status ?? "Available"
                : NormalizeStatus(dto.Status);

        await _busRepository.UpdateAsync(bus);
        await _busRepository.SaveChangesAsync();

        var updatedBus =
            await _busRepository.GetByIdAsync(busId)
            ?? bus;

        return _mapper.Map<BusDto>(updatedBus);
    }

    public async Task DeleteAsync(
        int currentUserId,
        int busId)
    {
        ValidateBusId(busId);

        var busOperator =
            await GetOperatorByUserIdAsync(
                currentUserId);

        var bus =
            await _busRepository.GetByIdAsync(busId);

        if (bus is null)
        {
            throw new KeyNotFoundException(
                $"Bus with ID {busId} was not found.");
        }

        EnsureBusOwnership(
            bus,
            busOperator.OperatorId);

        await _busRepository.DeleteAsync(busId);
        await _busRepository.SaveChangesAsync();
    }

    private async Task<BusOperator>
        GetOperatorByUserIdAsync(int currentUserId)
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

    private async Task EnsureBusTypeExistsAsync(
        int busTypeId)
    {
        var busType =
            await _busTypeRepository.GetByIdAsync(
                busTypeId);

        if (busType is null)
        {
            throw new KeyNotFoundException(
                $"Bus type with ID {busTypeId} " +
                "was not found.");
        }
    }

    private static void EnsureBusOwnership(
        Bus bus,
        int currentOperatorId)
    {
        if (bus.OperatorId != currentOperatorId)
        {
            throw new UnauthorizedAccessException(
                "You are not authorized to access " +
                "another Bus Operator's bus.");
        }
    }

    private static string
        NormalizeRegistrationNumber(
            string registrationNumber)
    {
        return registrationNumber
            .Trim()
            .ToUpperInvariant();
    }

    private static string NormalizeStatus(
        string status)
    {
        var normalizedStatus =
            status.Trim().ToLowerInvariant();

        return normalizedStatus switch
        {
            "available" => "Available",

            "unavailable" => "Unavailable",

            "maintenance" => "Maintenance",

            "inactive" => "Inactive",

            _ => throw new ArgumentException(
                "Invalid bus status.")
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