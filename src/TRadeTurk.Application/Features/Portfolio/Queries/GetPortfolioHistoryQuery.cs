// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using MediatR;
using TRadeTurk.Application.DTOs;

namespace TRadeTurk.Application.Features.Portfolio.Queries;

public class GetPortfolioHistoryQuery : IRequest<IReadOnlyCollection<PortfolioHistoryPointDto>>
{
    public string Range { get; set; } = "7D";
}
