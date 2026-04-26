using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicStore.Infrastructure.Data;
using MusicStore.Presentation.Models.Home;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly MusicShopContext _context;

    public HomeController(MusicShopContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var model = new HomeIndexViewModel
        {
            Today = DateTime.Today
        };

        if (User.IsInRole(UserRoles.Admin))
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            model.SalesTodayCount = await _context.Sales
                .CountAsync(s => s.SaleDate >= today && s.SaleDate < tomorrow);

            model.RevenueToday = await _context.SaleDetails
                .Where(sd => sd.Sale != null &&
                             sd.Sale.SaleDate >= today &&
                             sd.Sale.SaleDate < tomorrow)
                .SumAsync(sd => (decimal?)(sd.FinalPrice * sd.Quantity)) ?? 0m;

            model.NewRepairsTodayCount = await _context.RepairRequests
                .CountAsync(r => r.ReceptionDate >= today && r.ReceptionDate < tomorrow);

            model.CompletedRepairsTodayCount = await _context.RepairRequests
                .CountAsync(r => r.IssueDate.HasValue &&
                                 r.IssueDate.Value >= today &&
                                 r.IssueDate.Value < tomorrow);

            model.OutOfStockProductsCount = await _context.Inventories
                .Where(i => i.Quantity <= 0)
                .Select(i => i.ProductId)
                .Distinct()
                .CountAsync();
        }

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView(model);

        return View(model);
    }
}