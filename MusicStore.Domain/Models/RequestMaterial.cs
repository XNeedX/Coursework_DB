using System;
using System.Collections.Generic;

namespace MusicStore.Domain.Models;

public partial class RequestMaterial
{
    public int RequestMaterialId { get; set; }

    public int? RequestId { get; set; }

    public int? ProductId { get; set; }

    public int Quantity { get; set; }

    public virtual Product? Product { get; set; }

    public virtual RepairRequest? Request { get; set; }
}
