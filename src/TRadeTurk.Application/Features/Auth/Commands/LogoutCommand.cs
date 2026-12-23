// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using System.Text.Json.Serialization;
using MediatR;

namespace TRadeTurk.Application.Features.Auth.Commands;

public class LogoutCommand : IRequest
{
    /// <summary>Read by the API from the HttpOnly refresh cookie; never bound from the request body.</summary>
    [JsonIgnore]
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>Set by the API from the authenticated principal; never bound from the request body.</summary>
    [JsonIgnore]
    public Guid UserId { get; set; }
}
