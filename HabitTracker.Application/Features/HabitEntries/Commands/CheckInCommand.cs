// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Application/Features/HabitEntries/Commands/CheckInCommand.cs

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using HabitTracker.Application.Common.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Interfaces;
using MediatR;

namespace HabitTracker.Application.Features.HabitEntries.Commands;

public record CheckInCommand(Guid HabitId, DateOnly Date, bool IsCompleted, string? Notes) : IRequest<Result>;

public class CheckInCommandHandler : IRequestHandler<CheckInCommand, Result>
{
    private readonly IRepository<Habit> _habitRepository;
    private readonly IRepository<HabitEntry> _entryRepository;
    private readonly IRepository<Streak> _streakRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public CheckInCommandHandler(
        IRepository<Habit> habitRepository,
        IRepository<HabitEntry> entryRepository,
        IRepository<Streak> streakRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _habitRepository = habitRepository;
        _entryRepository = entryRepository;
        _streakRepository = streakRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(CheckInCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
            return Result.Fail("Unauthorized");

        var habit = await _habitRepository.GetByIdAsync(request.HabitId, cancellationToken);
        if (habit == null || habit.UserId != _currentUserService.UserId)
            return Result.Fail("Habit not found or access denied.");

        var entries = await _entryRepository.FindAsync(e => e.HabitId == request.HabitId && e.Date == request.Date, cancellationToken);
        var entry = entries.FirstOrDefault();

        if (entry == null)
        {
            entry = HabitEntry.Create(request.HabitId, request.Date, request.IsCompleted, request.Notes);
            _entryRepository.Add(entry);
        }
        else
        {
            entry.ToggleCompletion(request.IsCompleted, request.Notes);
            _entryRepository.Update(entry);
        }

        // Handle streak logic if it's marked completed today
        if (request.IsCompleted)
        {
            var streaks = await _streakRepository.FindAsync(s => s.HabitId == request.HabitId, cancellationToken);
            var streak = streaks.FirstOrDefault();
            if (streak != null && (streak.LastCompletedDate == null || streak.LastCompletedDate.Value < request.Date))
            {
                // Basic logic: Increment if next day. In a full robust app, we'd check if `request.Date` is the immediately next expected day based on Frequency
                streak.Increment(request.Date);
                _streakRepository.Update(streak);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
