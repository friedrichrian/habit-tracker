// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Application/Features/Analytics/Queries/GetAnalyticsSummaryQuery.cs

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using HabitTracker.Application.Common.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Interfaces;
using HabitTracker.Shared.DTOs.Analytics;
using MediatR;

namespace HabitTracker.Application.Features.Analytics.Queries;

public record GetAnalyticsSummaryQuery() : IRequest<Result<AnalyticsSummaryDto>>;

public class GetAnalyticsSummaryQueryHandler : IRequestHandler<GetAnalyticsSummaryQuery, Result<AnalyticsSummaryDto>>
{
    private readonly IRepository<Habit> _habitRepository;
    private readonly IRepository<HabitEntry> _entryRepository;
    private readonly IRepository<Streak> _streakRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetAnalyticsSummaryQueryHandler(
        IRepository<Habit> habitRepository,
        IRepository<HabitEntry> entryRepository,
        IRepository<Streak> streakRepository,
        ICurrentUserService currentUserService)
    {
        _habitRepository = habitRepository;
        _entryRepository = entryRepository;
        _streakRepository = streakRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<AnalyticsSummaryDto>> Handle(GetAnalyticsSummaryQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
            return Result.Fail("Unauthorized");

        var userId = _currentUserService.UserId;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var sevenDaysAgo = today.AddDays(-7);

        var habits = await _habitRepository.FindAsync(h => h.UserId == userId, cancellationToken);
        var habitIds = habits.Select(h => h.Id).ToList();

        var entries = await _entryRepository.FindAsync(e => habitIds.Contains(e.HabitId), cancellationToken);
        var streaks = await _streakRepository.FindAsync(s => habitIds.Contains(s.HabitId), cancellationToken);

        var totalHabits = habits.Count;
        var completedToday = entries.Count(e => e.Date == today && e.IsCompleted);
        var longestActiveStreak = streaks.Any() ? streaks.Max(s => s.CurrentStreak) : 0;

        var last7DaysEntries = entries.Where(e => e.Date >= sevenDaysAgo && e.Date <= today).ToList();
        
        // Simple metric: (completed in last 7 days) / (total habits * 7)
        double completionRate = 0;
        if (totalHabits > 0)
        {
            completionRate = (double)last7DaysEntries.Count(e => e.IsCompleted) / (totalHabits * 7) * 100;
        }

        return Result.Ok(new AnalyticsSummaryDto(
            totalHabits, 
            completedToday, 
            longestActiveStreak, 
            Math.Round(completionRate, 2)));
    }
}
