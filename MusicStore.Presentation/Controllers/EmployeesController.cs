using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FluentValidation;
using FluentValidation.AspNetCore;
using MusicStore.Domain.Models;
using MusicStore.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MusicStore.Presentation.Security;

namespace MusicStore.Presentation.Controllers
{
    [Authorize(Roles = UserRoles.Admin)]
    public class EmployeesController : Controller
    {
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IRepository<Position> _positionRepository; // Для выпадающего списка должностей
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<Employee> _validator; // Валидатор

        public EmployeesController(
            IRepository<Employee> employeeRepository,
            IRepository<Position> positionRepository,
            IUnitOfWork unitOfWork,
            IValidator<Employee> validator)
        {
            _employeeRepository = employeeRepository;
            _positionRepository = positionRepository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        // GET: Employees
        public async Task<IActionResult> Index()
        {
            var employees = await _employeeRepository.Query().Include(e => e.Position).ToListAsync();
            if (IsAjax()) return PartialView(employees);
            return View(employees);
        }

        // GET: Employees/Create
        public async Task<IActionResult> Create()
        {
            // Загружаем должности для выпадающего списка
            var positions = await _positionRepository.GetAllAsync();
            ViewBag.Positions = new SelectList(positions, "PositionId", "Title");

            return PartialView();
        }

        // POST: Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            // 1. Проверяем данные
            var validationResult = await _validator.ValidateAsync(employee);

            if (!validationResult.IsValid)
            {
                // 2. Копируем ошибки для HTML
                validationResult.AddToModelState(ModelState);

                // 3. ЗАНОВО загружаем должности, иначе при возврате формы список будет пустым и сайт упадет
                var positions = await _positionRepository.GetAllAsync();
                ViewBag.Positions = new SelectList(positions, "PositionId", "Title", employee.PositionId);

                return PartialView(employee);
            }

            // 4. Сохраняем в базу
            await _employeeRepository.AddAsync(employee);
            await _unitOfWork.SaveChangesAsync();

            if (IsAjax()) return Json(new { success = true, message = "Сотрудник добавлен!" });
            return RedirectToAction(nameof(Index));
        }

        private bool IsAjax() => Request.Headers["X-Requested-With"] == "XMLHttpRequest";
    }
}