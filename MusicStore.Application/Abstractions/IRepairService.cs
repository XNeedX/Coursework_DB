using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MusicStore.Domain.Models;

namespace MusicStore.Application.Interfaces;

public interface IRepairService
{
    Task CreateRepairRequestAsync(RepairRequest request);
    Task CloseRepairRequestAsync(int requestId, string? repairNotes, IReadOnlyCollection<PerformedRepairService> services);
}

public sealed class PerformedRepairService
{
    public int ServiceId { get; init; }
    public decimal? ActualPrice { get; init; }
}