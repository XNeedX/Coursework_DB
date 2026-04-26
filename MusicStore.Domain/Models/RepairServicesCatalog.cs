using System;
using System.Collections.Generic;

namespace MusicStore.Domain.Models;

public partial class RepairServicesCatalog
{
    public int ServiceId { get; set; }

    public string ServiceName { get; set; } = null!;

    public decimal StandardPrice { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<RequestService> RequestServices { get; set; } = new List<RequestService>();
}
