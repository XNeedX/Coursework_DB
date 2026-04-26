using Microsoft.EntityFrameworkCore;
using MusicStore.Application.Interfaces;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;

namespace MusicStore.Application.Services;

public class SaleService : ISaleService
{
    private readonly IRepository<Sale> _saleRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Inventory> _inventoryRepository;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SaleService(
        IRepository<Sale> saleRepository,
        IRepository<Product> productRepository,
        IRepository<Inventory> inventoryRepository,
        IRepository<Customer> customerRepository,
        IUnitOfWork unitOfWork)
    {
        _saleRepository = saleRepository;
        _productRepository = productRepository;
        _inventoryRepository = inventoryRepository;
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Sale>> GetAllSalesAsync() => await _saleRepository.Query()
        .Include(s => s.Employee)
        .Include(s => s.Customer)
        .Include(s => s.SaleDetails)
            .ThenInclude(sd => sd.Product)
        .ToListAsync();

    public async Task CreateSaleAsync(int employeeId, int? customerId, Dictionary<int, int> cart)
    {
        if (cart == null || cart.Count == 0) throw new ArgumentException("Корзина пуста");

        decimal discount = 0;
        if (customerId.HasValue)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId.Value);
            discount = 0.05m;
        }

        var sale = new Sale
        {
            SaleDate = DateTime.Now,
            EmployeeId = employeeId,
            CustomerId = customerId,
            SaleDetails = new List<SaleDetail>()
        };

        foreach (var item in cart)
        {
            int productId = item.Key;
            int quantity = item.Value;

            var product = await _productRepository.GetByIdAsync(productId)
                ?? throw new Exception($"Товар с ID {productId} не найден");

            var inventory = await _inventoryRepository.Query()
                .FirstOrDefaultAsync(i => i.ProductId == productId && i.WarehouseId == 1);

            if (inventory == null || inventory.Quantity < quantity)
                throw new Exception($"Недостаточно товара '{product.Name}' на складе");

            inventory.Quantity -= quantity;
            _inventoryRepository.Update(inventory);

            decimal finalPrice = product.Price * (1 - discount);
            sale.SaleDetails.Add(new SaleDetail
            {
                ProductId = productId,
                Quantity = quantity,
                FinalPrice = finalPrice
            });
        }

        await _saleRepository.AddAsync(sale);
        await _unitOfWork.SaveChangesAsync();
    }
}