using Microsoft.AspNetCore.Mvc;
using MusicStore.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class ReportsController : Controller
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService) => _reportService = reportService;

    public IActionResult Index()
    {
        if (IsAjax()) return PartialView();
        return View();
    }

    public async Task<IActionResult> MonthlySummary(int year, int month)
    {
        var report = await _reportService.GetMonthlySummaryAsync(year, month);
        ViewBag.Report = report;
        if (IsAjax()) return PartialView();
        return View();
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}