// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.API/Services/CurrentUserService.cs

using System;
using System.Security.Claims;
using HabitTracker.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace HabitTracker.API.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid UserId
    {
        get
        {
            var idString = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(idString, out var id) ? id : Guid.Empty;
        }
    }

    public bool IsAuthenticated => UserId != Guid.Empty;
}
