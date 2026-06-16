// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Domain/Entities/HabitEntry.cs

using System;

namespace HabitTracker.Domain.Entities;

/// <summary>
/// Represents a daily check-in/completion for a habit.
/// </summary>
public class HabitEntry
{
    public Guid Id { get; private set; }
    public Guid HabitId { get; private set; }
    public DateOnly Date { get; private set; }
    public bool IsCompleted { get; private set; }
    public string? Notes { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    // Navigation properties
    public Habit? Habit { get; private set; }

    private HabitEntry() { }

    public static HabitEntry Create(Guid habitId, DateOnly date, bool isCompleted, string? notes = null)
    {
        return new HabitEntry
        {
            Id = Guid.NewGuid(),
            HabitId = habitId,
            Date = date,
            IsCompleted = isCompleted,
            Notes = notes,
            CompletedAtUtc = isCompleted ? DateTime.UtcNow : null
        };
    }

    public void ToggleCompletion(bool isCompleted, string? notes = null)
    {
        IsCompleted = isCompleted;
        Notes = notes ?? Notes;
        CompletedAtUtc = isCompleted ? DateTime.UtcNow : null;
    }
}
