using System;
using System.Collections.Generic;

namespace MusicStore.Domain.Models;

public partial class Warehouse
{
    public int WarehouseId { get; set; }

    public string Name { get; set; } = null!;

    public string? Address { get; set; }

    public virtual ICollection<DeliveryDetail> DeliveryDetails { get; set; } = new List<DeliveryDetail>();

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
}
