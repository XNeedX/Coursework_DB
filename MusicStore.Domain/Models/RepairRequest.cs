using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicStore.Domain.Models;

public partial class RepairRequest
{
    public int RequestId { get; set; }

    public DateTime ReceptionDate { get; set; }

    public DateTime? IssueDate { get; set; }

    public string IssueDescription { get; set; } = null!;

    public int? CustomerId { get; set; }

    public int? EmployeeId { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<RequestMaterial> RequestMaterials { get; set; } = new List<RequestMaterial>();

    public virtual ICollection<RequestService> RequestServices { get; set; } = new List<RequestService>();

    [Column("repair_notes")]
    public string? RepairNotes { get; set; }
}
