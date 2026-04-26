using System;
using System.Collections.Generic;

namespace MusicStore.Domain.Models;

public partial class Supplier
{
    public int SupplierId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? ContactPhone { get; set; }

    public string? Email { get; set; }

    public string? Requisites { get; set; }

    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}
