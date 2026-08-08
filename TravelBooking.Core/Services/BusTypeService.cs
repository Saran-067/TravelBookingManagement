using AutoMapper;
using TravelBooking.Core.DTO.BusType;
using TravelBooking.Core.Interfaces;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class BusTypeService : IBusTypeService
{
    private readonly IBusTypeRepository
        _busTypeRepository;

    private readonly IMapper _mapper;

    public BusTypeService(
        IBusTypeRepository busTypeRepository,
        IMapper mapper)
    {
        _busTypeRepository = busTypeRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<BusTypeDto>>
        GetAllAsync()
    {
        var busTypes =
            await _busTypeRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<BusTypeDto>>(
            busTypes);
    }

    public async Task<BusTypeDto?> GetByIdAsync(
        int busTypeId)
    {
        ValidateBusTypeId(busTypeId);

        var busType =
            await _busTypeRepository.GetByIdAsync(
                busTypeId);

        return busType is null
            ? null
            : _mapper.Map<BusTypeDto>(busType);
    }

    public async Task<BusTypeDto> CreateAsync(
        CreateBusType dto)
    {
        var busTypeName =
            dto.BusTypeName.Trim();

        var existingBusType =
            await _busTypeRepository.GetByNameAsync(
                busTypeName);

        if (existingBusType is not null)
        {
            throw new InvalidOperationException(
                $"Bus type '{busTypeName}' already exists.");
        }

        var busType =
            _mapper.Map<BusType>(dto);

        busType.BusTypeName = busTypeName;

        await _busTypeRepository.AddAsync(busType);
        await _busTypeRepository.SaveChangesAsync();

        return _mapper.Map<BusTypeDto>(busType);
    }

    public async Task<BusTypeDto> UpdateAsync(
        int busTypeId,
        UpdateBusTypeDto dto)
    {
        ValidateBusTypeId(busTypeId);

        var busType =
            await _busTypeRepository.GetByIdAsync(
                busTypeId);

        if (busType is null)
        {
            throw new KeyNotFoundException(
                $"Bus type with ID {busTypeId} was not found.");
        }

        var busTypeName =
            dto.BusTypeName.Trim();

        var existingBusType =
            await _busTypeRepository.GetByNameAsync(
                busTypeName);

        if (existingBusType is not null &&
            existingBusType.BusTypeId != busTypeId)
        {
            throw new InvalidOperationException(
                $"Bus type '{busTypeName}' already exists.");
        }

        _mapper.Map(dto, busType);

        busType.BusTypeName = busTypeName;

        await _busTypeRepository.UpdateAsync(busType);
        await _busTypeRepository.SaveChangesAsync();

        return _mapper.Map<BusTypeDto>(busType);
    }

    public async Task DeleteAsync(int busTypeId)
    {
        ValidateBusTypeId(busTypeId);

        var busType =
            await _busTypeRepository.GetByIdAsync(
                busTypeId);

        if (busType is null)
        {
            throw new KeyNotFoundException(
                $"Bus type with ID {busTypeId} was not found.");
        }

        await _busTypeRepository.DeleteAsync(
            busTypeId);

        await _busTypeRepository.SaveChangesAsync();
    }

    private static void ValidateBusTypeId(
        int busTypeId)
    {
        if (busTypeId <= 0)
        {
            throw new ArgumentException(
                "Bus type ID must be greater than zero.");
        }
    }
}