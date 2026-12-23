// free signals: https://194-242-56-10.sslip.io/m/gh
namespace TRadeTurk.Application.Common.Interfaces;

public interface ICurrentUserContext
{
    Guid? UserId { get; }
    void SetUserId(Guid userId);
}
