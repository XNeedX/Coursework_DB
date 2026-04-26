using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class InventoriesController : Controller
{
    private readonly IRepository<Inventory> _inventoryRepo;
    private readonly IRepository<Product> _productRepo;
    private readonly IRepository<Warehouse> _warehouseRepo;
    private readonly IUnitOfWork _uow;

    public InventoriesController(
        IRepository<Inventory> inventoryRepo,
        IRepository<Product> productRepo,
        IRepository<Warehouse> warehouseRepo,
        IUnitOfWork uow)
    {
        _inventoryRepo = inventoryRepo;
        _productRepo = productRepo;
        _warehouseRepo = warehouseRepo;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var inventories = await _inventoryRepo.Query()
            .Include(i => i.Product)
            .Include(i => i.Warehouse)
            .ToListAsync();

        ViewBag.Products = new SelectList(await _productRepo.GetAllAsync(), "ProductId", "Name");
        ViewBag.Warehouses = new SelectList(await _warehouseRepo.GetAllAsync(), "WarehouseId", "Name");
        if (IsAjax()) return PartialView(inventories);
        return View(inventories);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Inventory inventory)
    {
        if (!inventory.ProductId.HasValue || !inventory.WarehouseId.HasValue)
        {
            return RedirectToAction(nameof(Index));
        }

        var existingInventory = await _inventoryRepo.Query()
            .FirstOrDefaultAsync(i =>
                i.ProductId == inventory.ProductId &&
                i.WarehouseId == inventory.WarehouseId);

        if (existingInventory != null)
        {
            existingInventory.Quantity += inventory.Quantity;
        }
        else
        {
            await _inventoryRepo.AddAsync(inventory);
        }

        await _uow.SaveChangesAsync();
        if (IsAjax()) return Json(new { success = true, message = "Остаток обновлен!" });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var inventory = await _inventoryRepo.GetByIdAsync(id);
        if (inventory != null)
        {
            _inventoryRepo.Remove(inventory);
            await _uow.SaveChangesAsync();
        }

        if (IsAjax()) return Json(new { success = true });
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}
