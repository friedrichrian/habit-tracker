// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.API/Controllers/AuthController.cs

using System.Threading.Tasks;
using HabitTracker.Application.Features.Auth.Commands;
using HabitTracker.Application.Features.Auth.Queries;
using HabitTracker.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;

namespace HabitTracker.API.Controllers;

public class AuthController : ApiControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await Mediator.Send(new RegisterCommand(request.Email, request.FullName, request.Password));
        return HandleResult(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await Mediator.Send(new LoginQuery(request.Email, request.Password));
        return HandleResult(result);
    }
}
