// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Domain/Entities/Habit.cs

using System;
using System.Collections.Generic;
using HabitTracker.Domain.Enums;

namespace HabitTracker.Domain.Entities;

/// <summary>
/// Represents a habit that a user wants to track.
/// </summary>
public class Habit
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string ColorTag { get; private set; } = string.Empty;
    
    public HabitFrequency Frequency { get; private set; }
    public DayOfWeekFlags CustomDays { get; private set; }
    
    public DateTime CreatedAtUtc { get; private set; }
    public int DisplayOrder { get; private set; }

    // Navigation properties
    public User? User { get; private set; }
    private readonly List<HabitEntry> _entries = new();
    public IReadOnlyCollection<HabitEntry> Entries => _entries.AsReadOnly();
    
    public Streak? Streak { get; private set; }
    public Reminder? Reminder { get; private set; }

    private Habit() { } // EF Core requires a parameterless constructor

    public static Habit Create(
        Guid userId, 
        string name, 
        string description, 
        string colorTag, 
        HabitFrequency frequency, 
        DayOfWeekFlags customDays, 
        int displayOrder)
    {
        return new Habit
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = name,
            Description = description,
            ColorTag = colorTag,
            Frequency = frequency,
            CustomDays = customDays,
            DisplayOrder = displayOrder,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    public void Update(
        string name, 
        string description, 
        string colorTag, 
        HabitFrequency frequency, 
        DayOfWeekFlags customDays)
    {
        Name = name;
        Description = description;
        ColorTag = colorTag;
        Frequency = frequency;
        CustomDays = customDays;
    }

    public void UpdateDisplayOrder(int displayOrder)
    {
        DisplayOrder = displayOrder;
    }
}
