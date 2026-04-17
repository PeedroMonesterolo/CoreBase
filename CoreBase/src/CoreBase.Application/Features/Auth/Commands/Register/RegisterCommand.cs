using MediatR;
using CoreBase.Application.DTOs.Auth;

namespace CoreBase.Application.Features.Auth.Commands.Register;

/// <summary>
/// Command for registering a new user
/// </summary>
public record RegisterCommand : IRequest<AuthResponseDto>
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public Guid TenantId { get; init; }
}
