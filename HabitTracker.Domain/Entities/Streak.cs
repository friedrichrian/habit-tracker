// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Domain/Entities/Streak.cs

using System;

namespace HabitTracker.Domain.Entities;

/// <summary>
/// Tracks the streak information for a habit.
/// </summary>
public class Streak
{
    public Guid Id { get; private set; }
    public Guid HabitId { get; private set; }
    public int CurrentStreak { get; private set; }
    public int LongestStreak { get; private set; }
    public DateOnly? LastCompletedDate { get; private set; }

    // Navigation properties
    public Habit? Habit { get; private set; }

    private Streak() { }

    public static Streak Create(Guid habitId)
    {
        return new Streak
        {
            Id = Guid.NewGuid(),
            HabitId = habitId,
            CurrentStreak = 0,
            LongestStreak = 0,
            LastCompletedDate = null
        };
    }

    public void Increment(DateOnly completedDate)
    {
        CurrentStreak++;
        if (CurrentStreak > LongestStreak)
        {
            LongestStreak = CurrentStreak;
        }
        LastCompletedDate = completedDate;
    }

    public void Reset()
    {
        CurrentStreak = 0;
    }
}
