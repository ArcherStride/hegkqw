// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using MediatR;
using TRadeTurk.Application.DTOs;

namespace TRadeTurk.Application.Features.Assets.Commands;

public class BuyAssetCommand : IRequest<TransactionResultDto>
{
    public string Symbol { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal RequestedPrice { get; set; }

    /// <summary>Optional slippage guard: reject the trade when the executed price deviates from RequestedPrice by more than this percentage.</summary>
    public decimal? MaxSlippagePercent { get; set; }
}
