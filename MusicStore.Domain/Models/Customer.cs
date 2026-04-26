using System;
using System.Collections.Generic;

namespace MusicStore.Domain.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string FullName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public int? TierId { get; set; }

    public virtual ICollection<RepairRequest> RepairRequests { get; set; } = new List<RepairRequest>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual LoyaltyTier? Tier { get; set; }
}
