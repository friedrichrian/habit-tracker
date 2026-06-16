// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.API/Controllers/AnalyticsController.cs

using System.Threading.Tasks;
using HabitTracker.Application.Features.Analytics.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HabitTracker.API.Controllers;

[Authorize]
public class AnalyticsController : ApiControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await Mediator.Send(new GetAnalyticsSummaryQuery());
        return HandleResult(result);
    }
}
