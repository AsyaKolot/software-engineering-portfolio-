using GtdAnalytics.Services.DTOs;

namespace GtdAnalytics.Services.Interfaces
{
    public interface IAnalyticsService
    {
        AnalyticsReportResult GetTop10CountriesReport();
        AnalyticsReportResult GetGroupActivityReport();
        AnalyticsReportResult GetYearlyDynamicsReport();
        AnalyticsReportResult GetUnresolvedExtendedIncidentsReport();
    }
}