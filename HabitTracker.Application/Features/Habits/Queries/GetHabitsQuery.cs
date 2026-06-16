// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Application/Features/Habits/Queries/GetHabitsQuery.cs

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using HabitTracker.Application.Common.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Interfaces;
using HabitTracker.Shared.DTOs.Habits;
using MediatR;

namespace HabitTracker.Application.Features.Habits.Queries;

public record GetHabitsQuery() : IRequest<Result<IReadOnlyList<HabitDto>>>;

public class GetHabitsQueryHandler : IRequestHandler<GetHabitsQuery, Result<IReadOnlyList<HabitDto>>>
{
    private readonly IRepository<Habit> _habitRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetHabitsQueryHandler(IRepository<Habit> habitRepository, ICurrentUserService currentUserService)
    {
        _habitRepository = habitRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<IReadOnlyList<HabitDto>>> Handle(GetHabitsQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
            return Result.Fail("Unauthorized");

        var habits = await _habitRepository.FindAsync(h => h.UserId == _currentUserService.UserId, cancellationToken);

        var dtos = habits.Select(h => new HabitDto(
            h.Id,
            h.Name,
            h.Description,
            h.ColorTag,
            h.Frequency,
            h.CustomDays,
            h.DisplayOrder
        )).OrderBy(h => h.DisplayOrder).ToList();

        return Result.Ok<IReadOnlyList<HabitDto>>(dtos);
    }
}
