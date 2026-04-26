using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicStore.Application.Interfaces;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers
{
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Cashier}")]
    public class SalesController : Controller
    {
        private readonly ISaleService _saleService;
        private readonly IRepository<Employee> _employeeRepo;
        private readonly IRepository<Customer> _customerRepo;
        private readonly IProductService _productService;

        public SalesController(ISaleService saleService, IRepository<Employee> empRepo, IRepository<Customer> custRepo, IProductService prodService)
        {
            _saleService = saleService;
            _employeeRepo = empRepo;
            _customerRepo = custRepo;
            _productService = prodService;
        }

        public async Task<IActionResult> Index()
        {
            var sales = await _saleService.GetAllSalesAsync();
            if (IsAjax()) return PartialView(sales);
            return View(sales);
        }

        // Форма оформления продажи
        public async Task<IActionResult> Create()
        {
            var cashiers = await _employeeRepo.Query()
                .Include(e => e.Position)
                .Where(e => e.Position != null && e.Position.Title.ToLower() == "кассир")
                .OrderBy(e => e.FullName)
                .ToListAsync();

            ViewBag.Employees = new SelectList(cashiers, "EmployeeId", "FullName");
            ViewBag.Customers = new SelectList(await _customerRepo.GetAllAsync(), "CustomerId", "FullName");
            ViewBag.Products = new SelectList(await _productService.GetAllProductsAsync(), "ProductId", "Name");
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Create(int employeeId, int? customerId, int productId, int quantity)
        {
            try
            {
                var cart = new Dictionary<int, int> { { productId, quantity } };
                await _saleService.CreateSaleAsync(employeeId, customerId, cart);
                if (IsAjax()) return Json(new { success = true, message = "Чек оформлен!" });
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                if (IsAjax()) return Json(new { success = false, message = ex.Message });
                return await Create(); 
            }
        }

        private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
    }
}