using System;
using System.Collections.Generic;

namespace MusicStore.Domain.Models;

public partial class LoyaltyTier
{
    public int TierId { get; set; }

    public string TierName { get; set; } = null!;

    public decimal DiscountPercentage { get; set; }

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
