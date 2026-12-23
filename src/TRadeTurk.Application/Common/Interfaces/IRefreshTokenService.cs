// free signals: https://194-242-56-10.sslip.io/m/gh
namespace TRadeTurk.Application.Common.Interfaces;

public interface IRefreshTokenService
{
    string CreateRefreshToken();
    string Hash(string refreshToken);
    DateTime GetExpiry();
}
