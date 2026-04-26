using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; 
using MusicStore.Application.Interfaces;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;

namespace MusicStore.Application.Services;

public class ReportService : IReportService
{
    private readonly IRepository<Sale> _saleRepository;
    private readonly IRepository<RepairRequest> _repairRepository;

    public ReportService(IRepository<Sale> saleRepo, IRepository<RepairRequest> repairRepo)
    {
        _saleRepository = saleRepo;
        _repairRepository = repairRepo;
    }

    public async Task<string> GetMonthlySummaryAsync(int year, int month)
    {
        var salesQuery = _saleRepository.Query()
            .Where(s => s.SaleDate.Year == year && s.SaleDate.Month == month);

        var repairsQuery = _repairRepository.Query()
            .Where(r => r.IssueDate.HasValue && r.IssueDate.Value.Year == year && r.IssueDate.Value.Month == month);

        int totalSalesCount = await salesQuery.CountAsync();
        int totalRepairsCount = await repairsQuery.CountAsync();

        return $"Отчет за {month}/{year}:\n" +
               $"Оформлено продаж: {totalSalesCount}\n" +
               $"Выполнено ремонтов: {totalRepairsCount}";
    }
}