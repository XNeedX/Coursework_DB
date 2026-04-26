using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class WarehousesController : Controller
{
    private readonly IRepository<Warehouse> _warehouseRepo;
    private readonly IUnitOfWork _uow;

    public WarehousesController(IRepository<Warehouse> warehouseRepo, IUnitOfWork uow)
    {
        _warehouseRepo = warehouseRepo;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var warehouses = await _warehouseRepo.GetAllAsync();
        if (IsAjax()) return PartialView(warehouses);
        return View(warehouses);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Warehouse warehouse)
    {
        if (string.IsNullOrWhiteSpace(warehouse.Name))
        {
            return RedirectToAction(nameof(Index));
        }

        await _warehouseRepo.AddAsync(warehouse);
        await _uow.SaveChangesAsync();
        if (IsAjax()) return Json(new { success = true, message = "Склад добавлен!" });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var warehouse = await _warehouseRepo.GetByIdAsync(id);
        if (warehouse != null)
        {
            _warehouseRepo.Remove(warehouse);
            await _uow.SaveChangesAsync();
        }

        if (IsAjax()) return Json(new { success = true });
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}
