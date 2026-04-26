using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicStore.Application.Interfaces;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using System;
using System.Linq;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers
{
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Master}")]
    public class RepairsController : Controller
    {
        private readonly IRepairService _repairService;
        private readonly IRepository<RepairRequest> _repairRepo;
        private readonly IRepository<RepairServicesCatalog> _serviceCatalogRepo;
        private readonly IRepository<Employee> _employeeRepo;
        private readonly IRepository<Customer> _customerRepo;
        private readonly IValidator<RepairRequest> _validator;

        public RepairsController(IRepairService repairService, IRepository<RepairRequest> repairRepo,
            IRepository<RepairServicesCatalog> serviceCatalogRepo, IRepository<Employee> empRepo,
            IRepository<Customer> custRepo, IValidator<RepairRequest> validator)
        {
            _repairService = repairService;
            _repairRepo = repairRepo;
            _serviceCatalogRepo = serviceCatalogRepo;
            _employeeRepo = empRepo;
            _customerRepo = custRepo;
            _validator = validator;
        }

        public async Task<IActionResult> Index()
        {
            var requests = await _repairRepo.Query()
                .Include(r => r.Customer) 
                .Include(r => r.Employee)
                .ToListAsync();           

            if (IsAjax()) return PartialView(requests);
            return View(requests);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Employees = await BuildMastersSelectListAsync();
            ViewBag.Customers = new SelectList(await _customerRepo.GetAllAsync(), "CustomerId", "FullName");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RepairRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                validationResult.AddToModelState(ModelState);

                ViewBag.Customers = new SelectList(await _customerRepo.GetAllAsync(), "CustomerId", "FullName", request.CustomerId);
                ViewBag.Employees = await BuildMastersSelectListAsync(request.EmployeeId);

                return PartialView(request);
            }

            await _repairService.CreateRepairRequestAsync(request);

            if (IsAjax()) return Json(new { success = true, message = "Заявка на ремонт создана!" });
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Close(int id)
        {
            var request = await _repairRepo.GetByIdAsync(id);
            if (request == null)
            {
                return NotFound();
            }

            await PopulateCloseFormLookupsAsync();
            return PartialView(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Close(int id, string repairNotes, int?[] serviceIds, decimal?[] actualPrices)
        {
            var request = await _repairRepo.GetByIdAsync(id);
            if (request == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(repairNotes))
            {
                ModelState.AddModelError("repairNotes", "Пожалуйста, опишите проделанную работу.");
                await PopulateCloseFormLookupsAsync(serviceIds, actualPrices);
                return PartialView(request);
            }

            var performedServices = serviceIds
                .Select((sid, index) => new { sid, index })
                .Where(x => x.sid.HasValue)
                .Select(x => new PerformedRepairService
                {
                    ServiceId = x.sid!.Value,
                    ActualPrice = x.index < actualPrices.Length ? actualPrices[x.index] : null
                })
                .ToList();

            if (!performedServices.Any())
            {
                ModelState.AddModelError("serviceIds", "Добавьте хотя бы одну оказанную услугу.");
                await PopulateCloseFormLookupsAsync(serviceIds, actualPrices);
                return PartialView(request);
            }

            await _repairService.CloseRepairRequestAsync(id, repairNotes, performedServices);

            if (IsAjax()) return Json(new { success = true, message = "Ремонт завершён!" });
            return RedirectToAction(nameof(Index));
        }

        private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        private async Task<SelectList> BuildMastersSelectListAsync(int? selectedEmployeeId = null)
        {
            var masters = await _employeeRepo.Query()
                .Include(e => e.Position)
                .Where(e => e.Position != null && e.Position.Title != null && e.Position.Title.ToLower() == "мастер")
                .OrderBy(e => e.FullName)
                .ToListAsync();

            return new SelectList(masters, "EmployeeId", "FullName", selectedEmployeeId);
        }

        private async Task PopulateCloseFormLookupsAsync(int?[]? serviceIds = null, decimal?[]? actualPrices = null)
        {
            ViewBag.Services = new SelectList(await _serviceCatalogRepo.GetAllAsync(), "ServiceId", "ServiceName");
            var selectedServiceIds = Enumerable.Repeat<int?>(null, 5).ToArray();
            var selectedActualPrices = Enumerable.Repeat<decimal?>(null, 5).ToArray();

            if (serviceIds != null)
            {
                for (var i = 0; i < Math.Min(5, serviceIds.Length); i++)
                {
                    selectedServiceIds[i] = serviceIds[i];
                }
            }

            if (actualPrices != null)
            {
                for (var i = 0; i < Math.Min(5, actualPrices.Length); i++)
                {
                    selectedActualPrices[i] = actualPrices[i];
                }
            }

            ViewBag.SelectedServiceIds = selectedServiceIds;
            ViewBag.ActualPrices = selectedActualPrices;
        }
    }
}