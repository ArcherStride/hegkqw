// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using MediatR;
using TRadeTurk.Application.DTOs;

namespace TRadeTurk.Application.Features.Portfolio.Queries;

public class GetPortfolioSummaryQuery : IRequest<PortfolioSummaryDto?>
{
    public Guid UserId { get; set; }
}
