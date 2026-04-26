using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class SaleDetailsController : Controller
{
    private readonly IRepository<SaleDetail> _detailRepo;
    private readonly IRepository<Sale> _saleRepo;
    private readonly IRepository<Product> _productRepo;
    private readonly IUnitOfWork _uow;

    public SaleDetailsController(
        IRepository<SaleDetail> detailRepo,
        IRepository<Sale> saleRepo,
        IRepository<Product> productRepo,
        IUnitOfWork uow)
    {
        _detailRepo = detailRepo;
        _saleRepo = saleRepo;
        _productRepo = productRepo;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var details = await _detailRepo.Query()
            .Include(d => d.Sale)
            .Include(d => d.Product)
            .ToListAsync();

        ViewBag.Sales = new SelectList(await _saleRepo.GetAllAsync(), "SaleId", "SaleId");
        ViewBag.Products = new SelectList(await _productRepo.GetAllAsync(), "ProductId", "Name");
        if (IsAjax()) return PartialView(details);
        return View(details);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SaleDetail detail)
    {
        if (!detail.SaleId.HasValue || !detail.ProductId.HasValue)
        {
            return RedirectToAction(nameof(Index));
        }

        await _detailRepo.AddAsync(detail);
        await _uow.SaveChangesAsync();
        if (IsAjax()) return Json(new { success = true, message = "Позиция чека добавлена!" });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var detail = await _detailRepo.GetByIdAsync(id);
        if (detail != null)
        {
            _detailRepo.Remove(detail);
            await _uow.SaveChangesAsync();
        }

        if (IsAjax()) return Json(new { success = true });
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}
