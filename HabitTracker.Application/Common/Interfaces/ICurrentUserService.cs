// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Application/Common/Interfaces/ICurrentUserService.cs

using System;

namespace HabitTracker.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
    bool IsAuthenticated { get; }
}
