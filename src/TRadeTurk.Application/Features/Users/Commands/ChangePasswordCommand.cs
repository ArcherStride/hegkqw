// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using MediatR;

namespace TRadeTurk.Application.Features.Users.Commands;

public class ChangePasswordCommand : IRequest<bool>
{
    public Guid UserId { get; set; }
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
