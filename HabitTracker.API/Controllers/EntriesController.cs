// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.API/Controllers/EntriesController.cs

using System;
using System.Threading.Tasks;
using HabitTracker.Application.Features.HabitEntries.Commands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HabitTracker.API.Controllers;

[Authorize]
public class EntriesController : ApiControllerBase
{
    public record CheckInRequest(DateOnly Date, bool IsCompleted, string? Notes);

    [HttpPost("{habitId}/checkin")]
    public async Task<IActionResult> CheckIn(Guid habitId, [FromBody] CheckInRequest request)
    {
        var command = new CheckInCommand(habitId, request.Date, request.IsCompleted, request.Notes);
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }
}
