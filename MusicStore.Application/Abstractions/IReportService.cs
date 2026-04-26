using System.Threading.Tasks;

namespace MusicStore.Application.Interfaces;

public interface IReportService
{
    Task<string> GetMonthlySummaryAsync(int year, int month);
}