    using AutoMapper;

    using Microsoft.AspNetCore.Identity;
    using TravelBooking.Core.Constants;
    using TravelBooking.Core.DTO.User;
    using TravelBooking.Core.Exceptions;
    using TravelBooking.Core.Interface;
    using TravelBooking.Core.Interfaces;
    using TravelBooking.Infra.Interfaces;
    using TravelBooking.Infra.Models;
using UnauthorizedAccessException = TravelBooking.Core.Exceptions.UnauthorizedAccessException;

namespace TravelBooking.Core.Services;

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IBusOperatorRepository _busOperatorRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(
            IUserRepository userRepository,
            IBusOperatorRepository busOperatorRepository,
            IMapper mapper,
            IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _busOperatorRepository = busOperatorRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users =
                await _userRepository.GetAllAsync();

            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetByIdAsync(int userId)
        {
            var user =
                await _userRepository.GetByIdAsync(userId);

            return user is null
                ? null
                : _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> CreateAsync(
            CreateUserDto dto,
            string currentUserRole)
        {
            var targetRoleId =
                DetermineTargetRole(
                    dto.RoleId,
                    currentUserRole);

            var normalizedEmail =
                dto.Email.Trim().ToLowerInvariant();

            var existingUser =
                await _userRepository.GetByEmailAsync(
                    normalizedEmail);

            if (existingUser is not null)
            {
                throw new DuplicateEmailException(
                    "An account with this email already exists.");
            }

            var user = _mapper.Map<User>(dto);

            // Use the role determined by business logic.
            // Do not directly trust dto.RoleId.
            user.RoleId = targetRoleId;

            user.Name = dto.Name.Trim();
            user.Email = normalizedEmail;
            user.Phone = dto.Phone.Trim();
            user.Gender = dto.Gender?.Trim();
            user.Address = dto.Address?.Trim();

            user.IsActive = true;
            user.CreatedDate = DateTime.UtcNow;
            user.UpdatedDate = null;

            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user,
                    dto.Password);

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            if (targetRoleId == RoleIds.BusOperator)
            {
                var busOperator = new BusOperator
                {
                    UserId = user.UserId,
                    OperatorName = string.IsNullOrWhiteSpace(user.Name) ? "Bus Operator" : user.Name,
                    Phone = user.Phone,
                    Address = user.Address ?? string.Empty,
                    Status = "Active"
                };

                await _busOperatorRepository.AddAsync(busOperator);
                await _busOperatorRepository.SaveChangesAsync();
            }

            var createdUser =
                await _userRepository.GetByIdAsync(user.UserId)
                ?? user;

            return _mapper.Map<UserDto>(createdUser);
        }

        public async Task<UserDto> UpdateAsync(
            int userId,
            UpdateUserDto dto)
        {
            var user =
                await _userRepository.GetByIdAsync(userId);

            if (user is null)
            {
                throw new KeyNotFoundException(
                    $"User with ID {userId} was not found.");
            }

            var normalizedEmail =
                dto.Email.Trim().ToLowerInvariant();

            var emailOwner =
                await _userRepository.GetByEmailAsync(
                    normalizedEmail);

            if (emailOwner is not null &&
                emailOwner.UserId != userId)
            {
                throw new DuplicateEmailException(
                    "Another user already uses this email.");
            }

            var existingRoleId = user.RoleId;

            _mapper.Map(dto, user);

            // Prevent ordinary update from changing the role.
            user.RoleId = existingRoleId;

            user.Name = dto.Name.Trim();
            user.Email = normalizedEmail;
            user.Phone = dto.Phone.Trim();
            user.Gender = dto.Gender?.Trim();
            user.Address = dto.Address?.Trim();
            user.IsActive = dto.IsActive;
            user.UpdatedDate = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task DeleteAsync(int userId)
        {
            var user =
                await _userRepository.GetByIdAsync(userId);

            if (user is null)
            {
                throw new KeyNotFoundException(
                    $"User with ID {userId} was not found.");
            }

            await _userRepository.DeleteAsync(userId);
            await _userRepository.SaveChangesAsync();
        }

        private static int DetermineTargetRole(
            int requestedRoleId,
            string currentUserRole)
        {
            // Admin can create only Bus Operator.
            if (currentUserRole == RoleNames.Admin)
            {
                if (requestedRoleId != RoleIds.BusOperator)
                {
                    throw new UnauthorizedAccessException(
                        "Admin can create only Bus Operator accounts.");
                }

                return RoleIds.BusOperator;
            }

            // Bus Operator can create only Driver.
            if (currentUserRole == RoleNames.BusOperator)
            {
                if (requestedRoleId != RoleIds.Driver)
                {
                    throw new UnauthorizedAccessException(
                        "Bus Operator can create only Driver accounts.");
                }

                return RoleIds.Driver;
            }

            throw new UnauthorizedAccessException(
                "You are not authorized to create this user.");
        }
    }