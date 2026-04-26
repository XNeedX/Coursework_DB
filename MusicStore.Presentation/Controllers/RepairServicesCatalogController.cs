using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Master}")]
public class RepairServicesCatalogController : Controller
{
    private readonly IRepository<RepairServicesCatalog> _serviceRepo;
    private readonly IUnitOfWork _uow;

    public RepairServicesCatalogController(IRepository<RepairServicesCatalog> serviceRepo, IUnitOfWork uow)
    {
        _serviceRepo = serviceRepo;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var services = await _serviceRepo.GetAllAsync();
        if (IsAjax()) return PartialView(services);
        return View(services);
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RepairServicesCatalog service)
    {
        if (string.IsNullOrWhiteSpace(service.ServiceName))
        {
            return RedirectToAction(nameof(Index));
        }

        await _serviceRepo.AddAsync(service);
        await _uow.SaveChangesAsync();
        if (IsAjax()) return Json(new { success = true, message = "Услуга добавлена!" });
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await _serviceRepo.GetByIdAsync(id);
        if (service != null)
        {
            _serviceRepo.Remove(service);
            await _uow.SaveChangesAsync();
        }

        if (IsAjax()) return Json(new { success = true });
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}
