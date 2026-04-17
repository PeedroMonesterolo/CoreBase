using MediatR;
using Microsoft.Extensions.Logging;
using CoreBase.Application.DTOs.Auth;
using CoreBase.Domain.Entities;
using CoreBase.Domain.Interfaces;
using CoreBase.Domain.Enums;

namespace CoreBase.Application.Features.Auth.Commands.Register;

/// <summary>
/// Handler for RegisterCommand - registers a new user
/// </summary>
public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<RegisterCommandHandler> _logger;

    public RegisterCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        ILogger<RegisterCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Attempting to register user with email: {Email}", request.Email);

        // Check if user already exists
        var existingUser = await _unitOfWork.Users.GetAllAsync(request.TenantId)
            .ContinueWith(t => t.Result.FirstOrDefault(u => u.Email == request.Email));

        if (existingUser != null)
        {
            _logger.LogWarning("Registration failed - email already exists: {Email}", request.Email);
            throw new InvalidOperationException($"User with email {request.Email} already exists");
        }

        // Hash password
        var (hash, salt) = _passwordHasher.HashPassword(request.Password);

        // Create user entity
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = hash,
            Salt = salt,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Role = UserRole.User,
            Status = UserStatus.Active,
            TenantId = request.TenantId,
            CreatedAt = DateTime.UtcNow
        };

        // Save user
        await _unitOfWork.Users.InsertAsync(user);
        await _unitOfWork.CommitAsync();

        _logger.LogInformation("User registered successfully: {UserId} - {Email}", user.Id, user.Email);

        // Generate tokens
        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        // Update user with refresh token
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.CommitAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15),
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role.ToString(),
                Status = user.Status.ToString()
            }
        };
    }
}
