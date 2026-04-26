using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicStore.Application.Interfaces;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class DeliveriesController : Controller
{
    private readonly ISupplyService _supplyService;
    private readonly IRepository<Delivery> _deliveryRepo;
    private readonly IRepository<Supplier> _supplierRepo;
    private readonly IUnitOfWork _uow;

    public DeliveriesController(
        ISupplyService supplyService,
        IRepository<Delivery> deliveryRepo,
        IRepository<Supplier> supplierRepo,
        IUnitOfWork uow)
    {
        _supplyService = supplyService;
        _deliveryRepo = deliveryRepo;
        _supplierRepo = supplierRepo;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var deliveries = await _deliveryRepo.Query()
            .Include(d => d.Supplier)
            .OrderByDescending(d => d.DeliveryDate)
            .ToListAsync();

        ViewBag.Suppliers = new SelectList(await _supplierRepo.GetAllAsync(), "SupplierId", "CompanyName");
        if (IsAjax()) return PartialView(deliveries);
        return View(deliveries);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Delivery delivery)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(Index));
        }

        if (delivery.DeliveryDate == default)
        {
            delivery.DeliveryDate = DateTime.Now;
        }

        await _deliveryRepo.AddAsync(delivery);
        await _uow.SaveChangesAsync();
        if (IsAjax()) return Json(new { success = true, message = "Поставка добавлена!" });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var delivery = await _deliveryRepo.GetByIdAsync(id);
        if (delivery != null)
        {
            _deliveryRepo.Remove(delivery);
            await _uow.SaveChangesAsync();
        }

        if (IsAjax()) return Json(new { success = true });
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Receive(int supplierId, int productId, int whId, int qty, decimal price)
    {
        var items = new List<DeliveryDetail>
        {
            new DeliveryDetail { ProductId = productId, WarehouseId = whId, Quantity = qty, PurchasePrice = price }
        };
        await _supplyService.ReceiveDeliveryAsync(supplierId, items);
        return RedirectToAction("Index", "Products");
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}