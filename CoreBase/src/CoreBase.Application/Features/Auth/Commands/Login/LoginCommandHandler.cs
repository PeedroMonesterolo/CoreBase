using MediatR;
using Microsoft.Extensions.Logging;
using CoreBase.Application.DTOs.Auth;
using CoreBase.Domain.Interfaces;
using CoreBase.Domain.Enums;

namespace CoreBase.Application.Features.Auth.Commands.Login;

/// <summary>
/// Handler for LoginCommand - authenticates a user
/// </summary>
public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<LoginCommandHandler> _logger;

    public LoginCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        ILogger<LoginCommandHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Attempting login for email: {Email}", request.Email);

        // Find user by email (in production, use a specific query)
        var users = await _unitOfWork.Users.GetAllAsync(Guid.Empty);
        var user = users.FirstOrDefault(u => u.Email == request.Email);

        if (user == null)
        {
            _logger.LogWarning("Login failed - user not found: {Email}", request.Email);
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // Check if account is active
        if (user.Status != UserStatus.Active)
        {
            _logger.LogWarning("Login failed - account inactive: {Email}, Status: {Status}", request.Email, user.Status);
            throw new UnauthorizedAccessException("Account is not active");
        }

        // Verify password
        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash, user.Salt))
        {
            // Increment failed login attempts
            user.FailedLoginAttempts++;
            user.LastFailedLoginAttempt = DateTime.UtcNow;
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.CommitAsync();

            _logger.LogWarning("Login failed - invalid password for: {Email}", request.Email);
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        // Reset failed login attempts on successful login
        user.FailedLoginAttempts = 0;
        user.LastFailedLoginAttempt = null;
        user.LastLoginAt = DateTime.UtcNow;

        // Generate tokens
        var accessToken = _jwtTokenService.GenerateAccessToken(user);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        // Update user with refresh token
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.CommitAsync();

        _logger.LogInformation("User logged in successfully: {UserId} - {Email}", user.Id, user.Email);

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
