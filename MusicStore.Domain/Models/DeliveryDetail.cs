using System;
using System.Collections.Generic;

namespace MusicStore.Domain.Models;

public partial class DeliveryDetail
{
    public int DeliveryDetailId { get; set; }

    public int? DeliveryId { get; set; }

    public int? ProductId { get; set; }

    public int? WarehouseId { get; set; }

    public int Quantity { get; set; }

    public decimal PurchasePrice { get; set; }

    public virtual Delivery? Delivery { get; set; }

    public virtual Product? Product { get; set; }

    public virtual Warehouse? Warehouse { get; set; }
}
