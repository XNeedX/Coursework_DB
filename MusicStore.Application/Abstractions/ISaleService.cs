using System.Collections.Generic;
using System.Threading.Tasks;
using MusicStore.Domain.Models;

namespace MusicStore.Application.Interfaces;

public interface ISaleService
{
    Task<IEnumerable<Sale>> GetAllSalesAsync();
    Task CreateSaleAsync(int employeeId, int? customerId, Dictionary<int, int> cart);
}