// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Application/Common/Interfaces/IJwtTokenGenerator.cs

using HabitTracker.Domain.Entities;

namespace HabitTracker.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
