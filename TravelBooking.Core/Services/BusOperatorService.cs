using AutoMapper;
using TravelBooking.Core.DTO.BusOperator;
using TravelBooking.Core.Interface;
using TravelBooking.Core.Interfaces;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;

namespace TravelBooking.Core.Services;

public class BusOperatorService
    : IBusOperatorService
{
    private readonly IBusOperatorRepository
        _busOperatorRepository;

    private readonly IMapper _mapper;

    public BusOperatorService(
        IBusOperatorRepository busOperatorRepository,
        IMapper mapper)
    {
        _busOperatorRepository =
            busOperatorRepository;

        _mapper = mapper;
    }

    public async Task<IEnumerable<BusOperatorDto>>
        GetAllAsync()
    {
        var busOperators =
            await _busOperatorRepository.GetAllAsync();

        return _mapper.Map<
            IEnumerable<BusOperatorDto>>(busOperators);
    }

    public async Task<BusOperatorDto?>
        GetMyProfileAsync(int currentUserId)
    {
        ValidateUserId(currentUserId);

        var busOperator =
            await _busOperatorRepository
                .GetByUserIdAsync(currentUserId);

        return busOperator is null
            ? null
            : _mapper.Map<BusOperatorDto>(busOperator);
    }

    public async Task<BusOperatorDto>
        CreateMyProfileAsync(
            int currentUserId,
            CreateBusOperatorDto dto)
    {
        ValidateUserId(currentUserId);

        var existingProfile =
            await _busOperatorRepository
                .GetByUserIdAsync(currentUserId);

        if (existingProfile is not null)
        {
            throw new InvalidOperationException(
                "A Bus Operator profile already exists " +
                "for this user.");
        }

        var busOperator =
            _mapper.Map<BusOperator>(dto);

        // Ownership always comes from the JWT.
        busOperator.UserId = currentUserId;

        busOperator.OperatorName =
            dto.OperatorName.Trim();

        busOperator.Phone =
            dto.Phone?.Trim();

        busOperator.Address =
            dto.Address?.Trim();

        busOperator.Status = "Active";

        await _busOperatorRepository.AddAsync(
            busOperator);

        await _busOperatorRepository.SaveChangesAsync();

        return _mapper.Map<BusOperatorDto>(
            busOperator);
    }

    public async Task<BusOperatorDto>
        UpdateMyProfileAsync(
            int currentUserId,
            UpdateBusOperatorDto dto)
    {
        ValidateUserId(currentUserId);

        // Lookup is performed using the JWT UserId.
        // The caller cannot update another operator.
        var busOperator =
            await _busOperatorRepository
                .GetByUserIdAsync(currentUserId);

        if (busOperator is null)
        {
            throw new KeyNotFoundException(
                "Bus Operator profile was not found.");
        }

        var existingUserId = busOperator.UserId;
        var existingStatus = busOperator.Status;

        _mapper.Map(dto, busOperator);

        // These values cannot be changed through update.
        busOperator.UserId = existingUserId;
        busOperator.Status = existingStatus;

        busOperator.OperatorName =
            dto.OperatorName.Trim();

        busOperator.Phone =
            dto.Phone?.Trim();

        busOperator.Address =
            dto.Address?.Trim();

        await _busOperatorRepository.UpdateAsync(
            busOperator);

        await _busOperatorRepository.SaveChangesAsync();

        return _mapper.Map<BusOperatorDto>(
            busOperator);
    }

    public async Task DeleteMyProfileAsync(
        int currentUserId)
    {
        ValidateUserId(currentUserId);

        var busOperator =
            await _busOperatorRepository
                .GetByUserIdAsync(currentUserId);

        if (busOperator is null)
        {
            throw new KeyNotFoundException(
                "Bus Operator profile was not found.");
        }

        await _busOperatorRepository.DeleteAsync(
            busOperator.OperatorId);

        await _busOperatorRepository.SaveChangesAsync();
    }

    private static void ValidateUserId(int userId)
    {
        if (userId <= 0)
        {
            throw new UnauthorizedAccessException(
                "The authenticated user ID is invalid.");
        }
    }
}