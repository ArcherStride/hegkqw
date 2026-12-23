// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using MediatR;
using TRadeTurk.Application.DTOs;

namespace TRadeTurk.Application.Features.Prices.Queries;

public class GetLivePriceQuery : IRequest<PriceDto>
{
    public string Symbol { get; set; } = string.Empty;
}
