// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using MediatR;
using TRadeTurk.Application.DTOs;

namespace TRadeTurk.Application.Features.Orders.Commands;

public class CancelOrderCommand : IRequest<OrderResultDto>
{
    public Guid Id { get; set; }
}
