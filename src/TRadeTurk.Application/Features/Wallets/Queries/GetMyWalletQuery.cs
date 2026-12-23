// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using MediatR;
using TRadeTurk.Application.DTOs;

namespace TRadeTurk.Application.Features.Wallets.Queries;

public class GetMyWalletQuery : IRequest<WalletDetailsDto?>
{
    public Guid UserId { get; set; }
}
