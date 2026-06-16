// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Shared/DTOs/Habits/HabitModels.cs

using System;
using HabitTracker.Domain.Enums;

namespace HabitTracker.Shared.DTOs.Habits;

public record HabitDto(
    Guid Id,
    string Name,
    string Description,
    string ColorTag,
    HabitFrequency Frequency,
    DayOfWeekFlags CustomDays,
    int DisplayOrder);

public record CreateHabitRequest(
    string Name,
    string Description,
    string ColorTag,
    HabitFrequency Frequency,
    DayOfWeekFlags CustomDays);

public record UpdateHabitRequest(
    string Name,
    string Description,
    string ColorTag,
    HabitFrequency Frequency,
    DayOfWeekFlags CustomDays);
