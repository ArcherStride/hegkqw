// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using MediatR;
using TRadeTurk.Application.DTOs;

namespace TRadeTurk.Application.Features.Assets.Queries;

public class GetUserAssetsQuery : IRequest<IReadOnlyCollection<AssetDto>>
{
    public Guid UserId { get; set; }
}
