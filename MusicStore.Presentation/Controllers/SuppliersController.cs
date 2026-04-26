using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class SuppliersController : Controller
{
    private readonly IRepository<Supplier> _supplierRepo;
    private readonly IUnitOfWork _uow;

    public SuppliersController(IRepository<Supplier> supplierRepo, IUnitOfWork uow)
    {
        _supplierRepo = supplierRepo;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var suppliers = await _supplierRepo.GetAllAsync();
        if (IsAjax()) return PartialView(suppliers);
        return View(suppliers);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Supplier supplier)
    {
        if (string.IsNullOrWhiteSpace(supplier.CompanyName))
        {
            return RedirectToAction(nameof(Index));
        }

        await _supplierRepo.AddAsync(supplier);
        await _uow.SaveChangesAsync();
        if (IsAjax()) return Json(new { success = true, message = "Поставщик добавлен!" });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var supplier = await _supplierRepo.GetByIdAsync(id);
        if (supplier != null)
        {
            _supplierRepo.Remove(supplier);
            await _uow.SaveChangesAsync();
        }

        if (IsAjax()) return Json(new { success = true });
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}
