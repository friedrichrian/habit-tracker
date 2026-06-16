// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Domain/Interfaces/IUnitOfWork.cs

using System.Threading;
using System.Threading.Tasks;

namespace HabitTracker.Domain.Interfaces;

/// <summary>
/// Unit of Work pattern interface for committing transactions.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
