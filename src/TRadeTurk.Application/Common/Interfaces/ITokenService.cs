// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using TRadeTurk.Domain.Entities;

namespace TRadeTurk.Application.Common.Interfaces;

public interface ITokenService
{
    string CreateToken(User user);
}
