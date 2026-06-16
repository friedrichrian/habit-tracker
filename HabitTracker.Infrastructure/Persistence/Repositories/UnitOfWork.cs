// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Infrastructure/Persistence/Repositories/UnitOfWork.cs

using System.Threading;
using System.Threading.Tasks;
using HabitTracker.Domain.Interfaces;

namespace HabitTracker.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
