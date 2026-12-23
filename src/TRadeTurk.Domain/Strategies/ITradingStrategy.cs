// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace TRadeTurk.Domain.Strategies;

public interface ITradingStrategy
{
    /// <summary>
    /// Stratejinin uygulanıp uygulanmayacağını belirten mantık.
    /// </summary>
    /// <param name="currentPrice">Mevcut fiyat</param>
    /// <param name="averageCost">Ortalama maliyet (opsiyonel)</param>
    /// <returns>İşlem yapılıp yapılmayacağı kararı</returns>
    bool ShouldExecute(decimal currentPrice, decimal? averageCost = null);
}
