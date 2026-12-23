// free signals: https://194-242-56-10.sslip.io/m/gh
namespace TRadeTurk.Application.DTOs;

public class WalletDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal FiatBalance { get; set; }
}
