using MediatR;
using CoreBase.Application.DTOs.Auth;

namespace CoreBase.Application.Features.Auth.Commands.Login;

/// <summary>
/// Command for user login
/// </summary>
public record LoginCommand : IRequest<AuthResponseDto>
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
