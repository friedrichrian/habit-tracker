// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Shared/DTOs/Auth/AuthModels.cs

namespace HabitTracker.Shared.DTOs.Auth;

public record RegisterRequest(string Email, string FullName, string Password);

public record LoginRequest(string Email, string Password);

public record AuthResponse(string Token, string Email, string FullName);
