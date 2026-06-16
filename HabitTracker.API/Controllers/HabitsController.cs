// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.API/Controllers/HabitsController.cs

using System;
using System.Threading.Tasks;
using HabitTracker.Application.Features.Habits.Commands;
using HabitTracker.Application.Features.Habits.Queries;
using HabitTracker.Shared.DTOs.Habits;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HabitTracker.API.Controllers;

[Authorize]
public class HabitsController : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetHabits()
    {
        var result = await Mediator.Send(new GetHabitsQuery());
        return HandleResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateHabit([FromBody] CreateHabitRequest request)
    {
        var command = new CreateHabitCommand(
            request.Name, 
            request.Description, 
            request.ColorTag, 
            request.Frequency, 
            request.CustomDays);
            
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHabit(Guid id, [FromBody] UpdateHabitRequest request)
    {
        var command = new UpdateHabitCommand(
            id,
            request.Name, 
            request.Description, 
            request.ColorTag, 
            request.Frequency, 
            request.CustomDays);
            
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHabit(Guid id)
    {
        var result = await Mediator.Send(new DeleteHabitCommand(id));
        return HandleResult(result);
    }
}
