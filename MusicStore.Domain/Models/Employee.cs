using System;
using System.Collections.Generic;

namespace MusicStore.Domain.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? PassportData { get; set; }

    public int? PositionId { get; set; }

    public string? Login { get; set; }

    public string? PasswordHash { get; set; }

    public virtual Position? Position { get; set; }

    public virtual ICollection<RepairRequest> RepairRequests { get; set; } = new List<RepairRequest>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
