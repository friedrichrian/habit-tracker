// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Domain/Entities/User.cs

using System;
using System.Collections.Generic;

namespace HabitTracker.Domain.Entities;

/// <summary>
/// Represents a user in the system.
/// </summary>
public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    // Navigation properties
    private readonly List<Habit> _habits = new();
    public IReadOnlyCollection<Habit> Habits => _habits.AsReadOnly();

    private User() { } // EF Core requires a parameterless constructor

    public static User Create(string email, string fullName, string passwordHash)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            FullName = fullName,
            PasswordHash = passwordHash,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
