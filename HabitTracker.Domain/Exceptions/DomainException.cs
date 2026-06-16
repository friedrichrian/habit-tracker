// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Domain/Exceptions/DomainException.cs

using System;

namespace HabitTracker.Domain.Exceptions;

/// <summary>
/// Base exception for domain logic violations.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }

    public DomainException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
