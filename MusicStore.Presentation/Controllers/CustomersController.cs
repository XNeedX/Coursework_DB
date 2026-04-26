using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers;

[Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Cashier}")]
public class CustomersController : Controller
{
    private readonly IRepository<Customer> _customerRepo;
    private readonly IRepository<LoyaltyTier> _tierRepo;
    private readonly IUnitOfWork _uow;
    private readonly IValidator<Customer> _validator;

    public CustomersController(
        IRepository<Customer> customerRepo,
        IRepository<LoyaltyTier> tierRepo,
        IUnitOfWork uow,
        IValidator<Customer> validator)
    {
        _customerRepo = customerRepo;
        _tierRepo = tierRepo;
        _uow = uow;
        _validator = validator;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _customerRepo.Query().Include(c => c.Tier).ToListAsync();
        ViewBag.Tiers = await BuildTiersSelectItemsAsync();
        if (IsAjax()) return PartialView(customers);
        return View(customers);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Tiers = new SelectList(await _tierRepo.GetAllAsync(), "TierId", "TierName");
        return PartialView();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Customer customer)
    {
        var validationResult = await _validator.ValidateAsync(customer);

        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(ModelState);
            ViewBag.Tiers = new SelectList(await _tierRepo.GetAllAsync(), "TierId", "TierName", customer.TierId);
            return PartialView(customer);
        }

        await _customerRepo.AddAsync(customer);
        await _uow.SaveChangesAsync();

        if (IsAjax()) return Json(new { success = true, message = "Клиент зарегистрирован!" });
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTier(int id, int? tierId)
    {
        var customer = await _customerRepo.GetByIdAsync(id);
        if (customer == null)
        {
            return RedirectToAction(nameof(Index));
        }

        customer.TierId = tierId;
        await _uow.SaveChangesAsync();

        if (IsAjax()) return Json(new { success = true, message = "Уровень лояльности обновлен!" });
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var customer = await _customerRepo.GetByIdAsync(id);
        if (customer != null)
        {
            _customerRepo.Remove(customer);
            await _uow.SaveChangesAsync();
        }
        if (IsAjax()) return Json(new { success = true });
        return RedirectToAction(nameof(Index));
    }

    private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";

    private async Task<List<SelectListItem>> BuildTiersSelectItemsAsync()
    {
        var tiers = await _tierRepo.GetAllAsync();
        return tiers
            .OrderBy(t => t.TierName)
            .Select(t => new SelectListItem { Value = t.TierId.ToString(), Text = t.TierName })
            .ToList();
    }
}