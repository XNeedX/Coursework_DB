using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MusicStore.Domain.Models;

namespace MusicStore.Application.Interfaces;

public interface ISupplyService
{
    Task ReceiveDeliveryAsync(int supplierId, List<DeliveryDetail> deliveryItems);
}