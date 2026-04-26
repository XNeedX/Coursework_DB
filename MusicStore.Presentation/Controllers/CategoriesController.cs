using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class CategoriesController : Controller
{
    private readonly IRepository<Category> _categoryRepo;
    private readonly IUnitOfWork _uow;

    public CategoriesController(IRepository<Category> categoryRepo, IUnitOfWork uow)
    {
        _categoryRepo = categoryRepo;
        _uow = uow;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _categoryRepo.GetAllAsync();
        if (IsAjax()) return PartialView(categories);
        return View(categories);
    }

    public IActionResult Create() => PartialView();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (ModelState.IsValid)
        {
            await _categoryRepo.AddAsync(category);
            await _uow.SaveChangesAsync();
            if (IsAjax()) return Json(new { success = true, message = "Категория добавлена!" });
            return RedirectToAction(nameof(Index));
        }
        return PartialView(category);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categoryRepo.GetByIdAsync(id);
        if (category != null)
        {
            _categoryRepo.Remove(category);
            await _uow.SaveChangesAsync();
        }
        if (IsAjax()) return Json(new { success = true });
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
}