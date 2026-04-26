using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicStore.Application.Interfaces;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers
{
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Cashier},{UserRoles.Master}")]
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly IRepository<Brand> _brandRepo;
        private readonly IRepository<Category> _categoryRepo;

        public ProductsController(
            IProductService productService,
            IRepository<Brand> brandRepo,
            IRepository<Category> categoryRepo)
        {
            _productService = productService;
            _brandRepo = brandRepo;
            _categoryRepo = categoryRepo;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();
            if (IsAjax()) return PartialView(products);
            return View(products);
        }

        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Create()
        {
            ViewBag.Brands = new SelectList(await _brandRepo.GetAllAsync(), "BrandId", "Name");
            ViewBag.Categories = new SelectList(await _categoryRepo.GetAllAsync(), "CategoryId", "Name");

            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                await _productService.AddProductAsync(product);
                if (IsAjax()) return Json(new { success = true, message = "Товар добавлен!" });
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Brands = new SelectList(await _brandRepo.GetAllAsync(), "BrandId", "Name", product.BrandId);
            ViewBag.Categories = new SelectList(await _categoryRepo.GetAllAsync(), "CategoryId", "Name", product.CategoryId);
            return PartialView(product);
        }

        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteProductAsync(id);
            if (IsAjax()) return Json(new { success = true });
            return RedirectToAction(nameof(Index));
        }

        private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
    }
}