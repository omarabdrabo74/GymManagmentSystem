using GymManagmentSystem.ViewModels.Analytics;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface IAnalyticsService
    {
        Task  <AnalyticsViewModel>  GetAnalyticsDataAsync(CancellationToken ct = default);
    }
}
