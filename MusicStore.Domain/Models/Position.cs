using System;
using System.Collections.Generic;

namespace MusicStore.Domain.Models;

public partial class Position
{
    public int PositionId { get; set; }

    public string Title { get; set; } = null!;

    public decimal BaseSalary { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
