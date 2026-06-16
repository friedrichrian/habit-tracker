// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Domain/Enums/DayOfWeekFlags.cs

using System;

namespace HabitTracker.Domain.Enums;

/// <summary>
/// Bitwise flags to represent custom days of the week for a habit.
/// </summary>
[Flags]
public enum DayOfWeekFlags
{
    None      = 0,
    Monday    = 1 << 0, // 1
    Tuesday   = 1 << 1, // 2
    Wednesday = 1 << 2, // 4
    Thursday  = 1 << 3, // 8
    Friday    = 1 << 4, // 16
    Saturday  = 1 << 5, // 32
    Sunday    = 1 << 6, // 64
    
    // Convenience masks
    Weekdays = Monday | Tuesday | Wednesday | Thursday | Friday,
    Weekend  = Saturday | Sunday,
    Everyday = Weekdays | Weekend
}
