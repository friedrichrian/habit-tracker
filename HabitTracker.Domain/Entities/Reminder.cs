// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Domain/Entities/Reminder.cs

using System;

namespace HabitTracker.Domain.Entities;

/// <summary>
/// Represents a reminder setting for a specific habit.
/// </summary>
public class Reminder
{
    public Guid Id { get; private set; }
    public Guid HabitId { get; private set; }
    public TimeSpan TimeOfDay { get; private set; }
    public bool IsEnabled { get; private set; }

    // Navigation properties
    public Habit? Habit { get; private set; }

    private Reminder() { }

    public static Reminder Create(Guid habitId, TimeSpan timeOfDay)
    {
        return new Reminder
        {
            Id = Guid.NewGuid(),
            HabitId = habitId,
            TimeOfDay = timeOfDay,
            IsEnabled = true
        };
    }

    public void UpdateTime(TimeSpan newTimeOfDay)
    {
        TimeOfDay = newTimeOfDay;
    }

    public void Toggle(bool isEnabled)
    {
        IsEnabled = isEnabled;
    }
}
