// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Shared/DTOs/Analytics/AnalyticsModels.cs

using System;
using System.Collections.Generic;

namespace HabitTracker.Shared.DTOs.Analytics;

public record AnalyticsSummaryDto(
    int TotalHabits,
    int CompletedToday,
    int LongestActiveStreak,
    double Last7DaysCompletionRate);

public record HabitAnalyticsDto(
    Guid HabitId,
    string HabitName,
    int CurrentStreak,
    int LongestStreak,
    double CompletionRate,
    List<DateOnly> Last30DaysCompletions);
