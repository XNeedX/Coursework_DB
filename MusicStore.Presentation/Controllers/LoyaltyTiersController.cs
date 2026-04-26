using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class LoyaltyTiersController : Controller
{
    private readonly IRepository<LoyaltyTier> _tierRepo;
    private readonly IUnitOfWork _uow;

    public LoyaltyTiersController(IRepository<LoyaltyTier> tierRepo, IUnitOfWork uow)
    {
        _tierRepo = tierRepo;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var tiers = await _tierRepo.GetAllAsync();
        if (IsAjax()) return PartialView(tiers);
        return View(tiers);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LoyaltyTier tier)
    {
        if (string.IsNullOrWhiteSpace(tier.TierName))
        {
            return RedirectToAction(nameof(Index));
        }

        await _tierRepo.AddAsync(tier);
        await _uow.SaveChangesAsync();
        if (IsAjax()) return Json(new { success = true, message = "Уровень лояльности добавлен!" });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var tier = await _tierRepo.GetByIdAsync(id);
        if (tier != null)
        {
            _tierRepo.Remove(tier);
            await _uow.SaveChangesAsync();
        }

        if (IsAjax()) return Json(new { success = true });
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}
