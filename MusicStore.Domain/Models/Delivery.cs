using System;
using System.Collections.Generic;

namespace MusicStore.Domain.Models;

public partial class Delivery
{
    public int DeliveryId { get; set; }

    public DateTime DeliveryDate { get; set; }

    public int? SupplierId { get; set; }

    public virtual ICollection<DeliveryDetail> DeliveryDetails { get; set; } = new List<DeliveryDetail>();

    public virtual Supplier? Supplier { get; set; }
}
