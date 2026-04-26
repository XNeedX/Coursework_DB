using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MusicStore.Infrastructure.Data;
using System.Linq;
using System.Threading.Tasks;
using System;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers
{
    [Authorize]
    public class QueriesController : Controller
    {
        private readonly MusicShopContext _context;

        public QueriesController(MusicShopContext context)
        {
            _context = context;
        }

        // 1. Товары, которых нет в наличии
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Cashier}")]
        public async Task<IActionResult> OutOfStockProducts()
        {
            var products = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Where(p => !_context.Inventories.Any(i => i.ProductId == p.ProductId) || 
                            _context.Inventories.Where(i => i.ProductId == p.ProductId).Sum(i => i.Quantity) == 0)
                .ToListAsync();

            ViewBag.QueryTitle = "Товары не в наличии";
            ViewBag.QueryDescription = "Список товаров, запасы которых на складах равны нулю или отсутствуют.";
            return View("ProductList", products);
        }

        // 2. Топ клиентов по сумме покупок
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Cashier}")]
        public async Task<IActionResult> TopCustomers()
        {
            var customers = await _context.Customers
                .Include(c => c.Tier)
                .Select(c => new TopCustomerVm
                {
                    Customer = c,
                    TotalSpent = c.Sales.SelectMany(s => s.SaleDetails).Sum(sd => sd.FinalPrice * sd.Quantity)
                })
                .OrderByDescending(x => x.TotalSpent)
                .Take(10)
                .ToListAsync();

            ViewBag.QueryTitle = "Топ 10 клиентов";
            ViewBag.QueryDescription = "Клиенты, принесшие наибольшую выручку за все время.";
            return View("CustomerTopList", customers);
        }

        // 3. Последние заявки в мастерскую
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Master}")]
        public async Task<IActionResult> RecentRepairs()
        {
            var repairs = await _context.RepairRequests
                .Include(r => r.Customer)
                .Include(r => r.Employee)
                .OrderByDescending(r => r.IssueDate)
                .Take(20)
                .ToListAsync();

            ViewBag.QueryTitle = "Последние ремонты";
            ViewBag.QueryDescription = "20 последних оформленных заявок на ремонт.";
            return View("RepairList", repairs);
        }

        // 4. Самые продаваемые товары
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Cashier}")]
        public async Task<IActionResult> BestSellingProducts()
        {
            var products = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Select(p => new ProductSalesVm
                {
                    Product = p,
                    TotalSold = p.SaleDetails.Sum(sd => sd.Quantity)
                })
                .Where(p => p.TotalSold > 0)
                .OrderByDescending(p => p.TotalSold)
                .Take(15)
                .ToListAsync();

            ViewBag.QueryTitle = "Хиты продаж";
            ViewBag.QueryDescription = "Топ 15 самых продаваемых товаров по количеству.";
            return View("ProductSalesList", products);
        }

        // 5. Продажи сотрудников
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> EmployeePerformance()
        {
            var performance = await _context.Employees
                .Include(e => e.Position)
                .Select(e => new EmployeePerformanceVm
                {
                    Employee = e,
                    TotalSalesAmount = e.Sales.SelectMany(s => s.SaleDetails).Sum(sd => sd.FinalPrice * sd.Quantity),
                    SalesCount = e.Sales.Count()
                })
                .OrderByDescending(e => e.TotalSalesAmount)
                .ToListAsync();

            ViewBag.QueryTitle = "Эффективность сотрудников";
            ViewBag.QueryDescription = "Общая сумма и количество продаж по каждому сотруднику.";
            return View("EmployeePerformanceList", performance);
        }

        // 6. Бюджетные товары (< 10000)
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Cashier},{UserRoles.Master}")]
        public async Task<IActionResult> BudgetProducts()
        {
            var products = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Where(p => p.Price < 10000)
                .OrderBy(p => p.Price)
                .ToListAsync();

            ViewBag.QueryTitle = "Бюджетные товары";
            ViewBag.QueryDescription = "Все товары стоимостью менее 10,000 руб.";
            return View("ProductList", products);
        }

        // 7. Последние поставки
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> RecentDeliveries()
        {
            var deliveries = await _context.Deliveries
                .Include(d => d.Supplier)
                .Include(d => d.DeliveryDetails)
                    .ThenInclude(dd => dd.Product)
                .OrderByDescending(d => d.DeliveryDate)
                .Take(10)
                .ToListAsync();

            ViewBag.QueryTitle = "Последние поставки";
            ViewBag.QueryDescription = "10 самых недавних поставок от поставщиков.";
            return View("DeliveryList", deliveries);
        }

        // 8. Популярные услуги мастерской
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Master}")]
        public async Task<IActionResult> PopularRepairServices()
        {
            var services = await _context.RepairServicesCatalogs
                .Select(s => new ServicePopularityVm
                {
                    Service = s,
                    TimesUsed = s.RequestServices.Count()
                })
                .OrderByDescending(s => s.TimesUsed)
                .ToListAsync();

            ViewBag.QueryTitle = "Популярные услуги";
            ViewBag.QueryDescription = "Услуги сервисного центра, отсортированные по частоте использования.";
            return View("ServicePopularityList", services);
        }

        // 9. Сводка по складам
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Cashier}")]
        public async Task<IActionResult> InventorySummary()
        {
            var inventory = await _context.Warehouses
                .Select(w => new WarehouseInventoryVm
                {
                    Warehouse = w,
                    TotalItems = w.Inventories.Sum(i => i.Quantity),
                    UniqueProducts = w.Inventories.Select(i => i.ProductId).Distinct().Count()
                })
                .ToListAsync();

            ViewBag.QueryTitle = "Сводка по складам";
            ViewBag.QueryDescription = "Общее количество товаров на каждом складе.";
            return View("WarehouseInventoryList", inventory);
        }

        // 10. Неактивные клиенты
        [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Cashier}")]
        public async Task<IActionResult> InactiveCustomers()
        {
            var customers = await _context.Customers
                .Include(c => c.Tier)
                .Where(c => !c.Sales.Any())
                .ToListAsync();

            ViewBag.QueryTitle = "Неактивные клиенты";
            ViewBag.QueryDescription = "Клиенты, зарегистрированные в системе, но еще не совершившие покупок.";
            return View("InactiveCustomersList", customers);
        }
    }

    // View Models
    public class TopCustomerVm { public MusicStore.Domain.Models.Customer Customer { get; set; } public decimal TotalSpent { get; set; } }
    public class ProductSalesVm { public MusicStore.Domain.Models.Product Product { get; set; } public int TotalSold { get; set; } }
    public class EmployeePerformanceVm { public MusicStore.Domain.Models.Employee Employee { get; set; } public decimal TotalSalesAmount { get; set; } public int SalesCount { get; set; } }
    public class ServicePopularityVm { public MusicStore.Domain.Models.RepairServicesCatalog Service { get; set; } public int TimesUsed { get; set; } }
    public class WarehouseInventoryVm { public MusicStore.Domain.Models.Warehouse Warehouse { get; set; } public int TotalItems { get; set; } public int UniqueProducts { get; set; } }
}
