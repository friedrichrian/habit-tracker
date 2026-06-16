// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Application/Features/Habits/Commands/DeleteHabitCommand.cs

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using HabitTracker.Application.Common.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Interfaces;
using MediatR;

namespace HabitTracker.Application.Features.Habits.Commands;

public record DeleteHabitCommand(Guid Id) : IRequest<Result>;

public class DeleteHabitCommandHandler : IRequestHandler<DeleteHabitCommand, Result>
{
    private readonly IRepository<Habit> _habitRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public DeleteHabitCommandHandler(
        IRepository<Habit> habitRepository, 
        IUnitOfWork unitOfWork, 
        ICurrentUserService currentUserService)
    {
        _habitRepository = habitRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(DeleteHabitCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
            return Result.Fail("Unauthorized");

        var habit = await _habitRepository.GetByIdAsync(request.Id, cancellationToken);

        if (habit == null || habit.UserId != _currentUserService.UserId)
            return Result.Fail("Habit not found or access denied.");

        _habitRepository.Remove(habit);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
