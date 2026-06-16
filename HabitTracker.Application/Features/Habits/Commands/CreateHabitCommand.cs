// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Application/Features/Habits/Commands/CreateHabitCommand.cs

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using FluentValidation;
using HabitTracker.Application.Common.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Enums;
using HabitTracker.Domain.Interfaces;
using MediatR;

namespace HabitTracker.Application.Features.Habits.Commands;

public record CreateHabitCommand(
    string Name,
    string Description,
    string ColorTag,
    HabitFrequency Frequency,
    DayOfWeekFlags CustomDays) : IRequest<Result<Guid>>;

public class CreateHabitCommandValidator : AbstractValidator<CreateHabitCommand>
{
    public CreateHabitCommandValidator()
    {
        RuleFor(v => v.Name).NotEmpty().MaximumLength(100);
        RuleFor(v => v.ColorTag).NotEmpty().MaximumLength(20);
        RuleFor(v => v.Frequency).IsInEnum();
    }
}

public class CreateHabitCommandHandler : IRequestHandler<CreateHabitCommand, Result<Guid>>
{
    private readonly IRepository<Habit> _habitRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public CreateHabitCommandHandler(
        IRepository<Habit> habitRepository, 
        IUnitOfWork unitOfWork, 
        ICurrentUserService currentUserService)
    {
        _habitRepository = habitRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result<Guid>> Handle(CreateHabitCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
            return Result.Fail("Unauthorized");

        var userId = _currentUserService.UserId;

        var habits = await _habitRepository.FindAsync(h => h.UserId == userId, cancellationToken);
        var displayOrder = habits.Count;

        var habit = Habit.Create(
            userId,
            request.Name,
            request.Description,
            request.ColorTag,
            request.Frequency,
            request.CustomDays,
            displayOrder);

        // Also initialize a streak for the new habit
        var streak = Streak.Create(habit.Id);

        _habitRepository.Add(habit);
        // Note: Streak repository logic or cascading insert setup would go here 
        // For CQRS purity, we might want a separate Streak repository, but Entity Framework will handle 
        // it if we add it via navigation properties or DbContext.

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok(habit.Id);
    }
}
