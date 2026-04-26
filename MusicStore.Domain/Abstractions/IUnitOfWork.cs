using System;
using System.Threading.Tasks;

namespace MusicStore.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    Task<int> SaveChangesAsync();
}