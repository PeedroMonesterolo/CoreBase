using MediatR;
using CoreBase.Application.DTOs.Auth;

namespace CoreBase.Application.Features.Auth.Commands.RefreshToken;

/// <summary>
/// Command for refreshing authentication tokens
/// </summary>
public record RefreshTokenCommand : IRequest<AuthResponseDto>
{
    public string AccessToken { get; init; } = string.Empty;
    public string RefreshToken { get; init; } = string.Empty;
}
