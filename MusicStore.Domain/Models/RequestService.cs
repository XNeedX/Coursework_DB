using System;
using System.Collections.Generic;

namespace MusicStore.Domain.Models;

public partial class RequestService
{
    public int RequestServiceId { get; set; }

    public int? RequestId { get; set; }

    public int? ServiceId { get; set; }

    public decimal ActualPrice { get; set; }

    public virtual RepairRequest? Request { get; set; }

    public virtual RepairServicesCatalog? Service { get; set; }
}
