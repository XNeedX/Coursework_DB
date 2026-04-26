using Microsoft.EntityFrameworkCore;
using MusicStore.Application.Interfaces;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;

namespace MusicStore.Application.Services;

public class SupplyService : ISupplyService
{
    private readonly IRepository<Delivery> _deliveryRepository;
    private readonly IRepository<Inventory> _inventoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SupplyService(
        IRepository<Delivery> deliveryRepo,
        IRepository<Inventory> inventoryRepo,
        IUnitOfWork uow)
    {
        _deliveryRepository = deliveryRepo;
        _inventoryRepository = inventoryRepo;
        _unitOfWork = uow;
    }

    public async Task ReceiveDeliveryAsync(int supplierId, List<DeliveryDetail> deliveryItems)
    {
        var delivery = new Delivery
        {
            SupplierId = supplierId,
            DeliveryDate = DateTime.Now,
            DeliveryDetails = deliveryItems
        };

        foreach (var item in deliveryItems)
        {
            var inventory = await _inventoryRepository.Query()
                .FirstOrDefaultAsync(i => i.ProductId == item.ProductId && i.WarehouseId == item.WarehouseId);

            if (inventory != null)
            {
                inventory.Quantity += item.Quantity;
                _inventoryRepository.Update(inventory);
            }
            else
            {
                await _inventoryRepository.AddAsync(new Inventory
                {
                    ProductId = item.ProductId ?? 0,
                    WarehouseId = item.WarehouseId ?? 0,
                    Quantity = item.Quantity
                });
            }
        }

        await _deliveryRepository.AddAsync(delivery);
        await _unitOfWork.SaveChangesAsync();
    }
}