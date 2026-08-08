using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TravelBooking.Core.Constants;
using TravelBooking.Core.DTO;
using TravelBooking.Core.DTO.User;
using TravelBooking.Core.Exceptions;
using TravelBooking.Core.Interfaces;
using TravelBooking.Infra.Interfaces;
using TravelBooking.Infra.Models;
using UnauthorizedAccessException = TravelBooking.Core.Exceptions.UnauthorizedAccessException;

namespace TravelBooking.Core.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepository,
        IMapper mapper,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegisterAsync(
        RegisterUserDto dto)
    {
        // Business rule:
        // Only Passenger and Admin can register publicly.
        if (dto.RoleId != RoleIds.Passenger &&
            dto.RoleId != RoleIds.Admin)
        {
            throw new UnauthorizedAccessException(
                "Only Passenger and Admin can register directly.");
        }

        var normalizedEmail =
            dto.Email.Trim().ToLowerInvariant();

        var existingUser =
            await _userRepository.GetByEmailAsync(normalizedEmail);

        if (existingUser is not null)
        {
            throw new DuplicateEmailException(
                "An account with this email already exists.");
        }

        var user = _mapper.Map<User>(dto);

        user.RoleId = dto.RoleId;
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

        var createdUser =
            await _userRepository.GetByIdAsync(user.UserId)
            ?? user;

        return new AuthResponseDto
        {
            Message = "User registered successfully.",
            User = _mapper.Map<UserDto>(createdUser)
        };
    }

    public async Task<LoginResponseDto> LoginAsync(
        LoginDto dto)
    {
        var normalizedEmail =
            dto.Email.Trim().ToLowerInvariant();

        var user =
            await _userRepository.GetByEmailAsync(normalizedEmail);

        if (user is null)
        {
            throw new InvalidCredentialsException(
                "Invalid email or password.");
        }

        var passwordResult =
            _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password);

        if (passwordResult ==
            PasswordVerificationResult.Failed)
        {
            throw new InvalidCredentialsException(
                "Invalid email or password.");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "Your account is inactive.");
        }

        if (passwordResult ==
            PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user,
                    dto.Password);

            user.UpdatedDate = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();
        }

        return GenerateToken(user);
    }

    private LoginResponseDto GenerateToken(User user)
    {
        var jwtKey =
            _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Jwt:Key is not configured.");

        var issuer =
            _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "Jwt:Issuer is not configured.");

        var audience =
            _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "Jwt:Audience is not configured.");

        if (!double.TryParse(
                _configuration["Jwt:DurationInMinutes"],
                out var durationInMinutes))
        {
            throw new InvalidOperationException(
                "Jwt:DurationInMinutes is invalid.");
        }

        var roleName =
            user.Role?.RoleName
            ?? throw new InvalidOperationException(
                "The user's role could not be loaded.");

        var claims = new List<Claim>
        {
            new(
                ClaimTypes.NameIdentifier,
                user.UserId.ToString()),

            new(
                ClaimTypes.Name,
                user.Name),

            new(
                ClaimTypes.Email,
                user.Email),

            new(
                ClaimTypes.Role,
                roleName),

            new(
                "roleId",
                user.RoleId.ToString()),

            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        var securityKey =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

        var signingCredentials =
            new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

        var expiration =
            DateTime.UtcNow.AddMinutes(durationInMinutes);

        var jwtToken =
            new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiration,
                signingCredentials: signingCredentials);

        var token =
            new JwtSecurityTokenHandler()
                .WriteToken(jwtToken);

        return new LoginResponseDto
        {
            Token = token,
            Expiration = expiration,
            User = _mapper.Map<UserDto>(user)
        };
    }
}
