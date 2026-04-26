using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class DeliveryDetailsController : Controller
{
    private readonly IRepository<DeliveryDetail> _detailRepo;
    private readonly IRepository<Delivery> _deliveryRepo;
    private readonly IRepository<Product> _productRepo;
    private readonly IRepository<Warehouse> _warehouseRepo;
    private readonly IUnitOfWork _uow;

    public DeliveryDetailsController(
        IRepository<DeliveryDetail> detailRepo,
        IRepository<Delivery> deliveryRepo,
        IRepository<Product> productRepo,
        IRepository<Warehouse> warehouseRepo,
        IUnitOfWork uow)
    {
        _detailRepo = detailRepo;
        _deliveryRepo = deliveryRepo;
        _productRepo = productRepo;
        _warehouseRepo = warehouseRepo;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var details = await _detailRepo.Query()
            .Include(d => d.Delivery)
            .Include(d => d.Product)
            .Include(d => d.Warehouse)
            .ToListAsync();

        ViewBag.Deliveries = new SelectList(await _deliveryRepo.GetAllAsync(), "DeliveryId", "DeliveryId");
        ViewBag.Products = new SelectList(await _productRepo.GetAllAsync(), "ProductId", "Name");
        ViewBag.Warehouses = new SelectList(await _warehouseRepo.GetAllAsync(), "WarehouseId", "Name");
        if (IsAjax()) return PartialView(details);
        return View(details);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DeliveryDetail detail)
    {
        if (!detail.DeliveryId.HasValue || !detail.ProductId.HasValue || !detail.WarehouseId.HasValue)
        {
            return RedirectToAction(nameof(Index));
        }

        await _detailRepo.AddAsync(detail);
        await _uow.SaveChangesAsync();
        if (IsAjax()) return Json(new { success = true, message = "Позиция поставки добавлена!" });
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
