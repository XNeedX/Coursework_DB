using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class PositionsController : Controller
{
    private readonly IRepository<Position> _positionRepo;
    private readonly IUnitOfWork _uow;

    public PositionsController(IRepository<Position> positionRepo, IUnitOfWork uow)
    {
        _positionRepo = positionRepo;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var positions = await _positionRepo.GetAllAsync();
        if (IsAjax()) return PartialView(positions);
        return View(positions);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Position position)
    {
        if (string.IsNullOrWhiteSpace(position.Title))
        {
            return RedirectToAction(nameof(Index));
        }

        await _positionRepo.AddAsync(position);
        await _uow.SaveChangesAsync();
        if (IsAjax()) return Json(new { success = true, message = "Должность добавлена!" });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var position = await _positionRepo.GetByIdAsync(id);
        if (position != null)
        {
            _positionRepo.Remove(position);
            await _uow.SaveChangesAsync();
        }

        if (IsAjax()) return Json(new { success = true });
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}
