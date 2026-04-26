using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class BrandsController : Controller
{
    private readonly IRepository<Brand> _brandRepo;
    private readonly IUnitOfWork _uow;

    public BrandsController(IRepository<Brand> brandRepo, IUnitOfWork uow)
    {
        _brandRepo = brandRepo;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var brands = await _brandRepo.GetAllAsync();
        if (IsAjax()) return PartialView(brands);
        return View(brands);
    }

    public IActionResult Create() => PartialView();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Brand brand)
    {
        if (ModelState.IsValid)
        {
            await _brandRepo.AddAsync(brand);
            await _uow.SaveChangesAsync();
            if (IsAjax()) return Json(new { success = true, message = "Бренд добавлен!" });
            return RedirectToAction(nameof(Index));
        }
        return PartialView(brand);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var brand = await _brandRepo.GetByIdAsync(id);
        if (brand != null)
        {
            _brandRepo.Remove(brand);
            await _uow.SaveChangesAsync();
        }
        if (IsAjax()) return Json(new { success = true });
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}