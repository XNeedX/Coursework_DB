using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MusicStore.Application.Interfaces;
using MusicStore.Domain.Interfaces;
using MusicStore.Domain.Models;

namespace MusicStore.Application.Services;

public class RepairService : IRepairService
{
    private readonly IRepository<RepairRequest> _repairRepository;
    private readonly IRepository<RequestService> _requestServiceRepository;
    private readonly IRepository<RepairServicesCatalog> _servicesCatalogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RepairService(
        IRepository<RepairRequest> repairRepo,
        IRepository<RequestService> requestServiceRepo,
        IRepository<RepairServicesCatalog> servicesCatalogRepo,
        IUnitOfWork uow)
    {
        _repairRepository = repairRepo;
        _requestServiceRepository = requestServiceRepo;
        _servicesCatalogRepository = servicesCatalogRepo;
        _unitOfWork = uow;
    }

    public async Task CreateRepairRequestAsync(RepairRequest request)
    {
        request.ReceptionDate = DateTime.Now;
        await _repairRepository.AddAsync(request);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CloseRepairRequestAsync(int requestId, string? repairNotes, IReadOnlyCollection<PerformedRepairService> services)
    {
        var request = await _repairRepository.GetByIdAsync(requestId);

        if (request != null && request.IssueDate == null)
        {
            request.IssueDate = DateTime.Now;
            request.RepairNotes = repairNotes;

            _repairRepository.Update(request);

            foreach (var item in services)
            {
                var service = await _servicesCatalogRepository.GetByIdAsync(item.ServiceId);
                if (service == null)
                {
                    throw new InvalidOperationException($"Услуга с ID={item.ServiceId} не найдена.");
                }

                var requestService = new RequestService
                {
                    RequestId = requestId,
                    ServiceId = item.ServiceId,
                    ActualPrice = item.ActualPrice ?? service.StandardPrice
                };

                await _requestServiceRepository.AddAsync(requestService);
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }
}