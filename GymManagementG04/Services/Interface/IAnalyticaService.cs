using GymManagementG04.ViewModel.Analytics;

namespace GymManagementG04.Services.Interface
{
    public interface IAnalyticaService
    {
        Task<AnalyticsViewModel> GetAnalyticaDataAsync(CancellationToken ct =default);
    }
}
