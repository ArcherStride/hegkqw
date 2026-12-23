// free signals: https://194-242-56-10.sslip.io/m/gh
using MediatR;
using TRadeTurk.Application.DTOs;

namespace TRadeTurk.Application.Features.Users.Queries;

public class GetCurrentUserQuery : IRequest<UserDto?>
{
    public Guid UserId { get; set; }
}
