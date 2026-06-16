// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Application/Features/Habits/Commands/UpdateHabitCommand.cs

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

public record UpdateHabitCommand(
    Guid Id,
    string Name,
    string Description,
    string ColorTag,
    HabitFrequency Frequency,
    DayOfWeekFlags CustomDays) : IRequest<Result>;

public class UpdateHabitCommandValidator : AbstractValidator<UpdateHabitCommand>
{
    public UpdateHabitCommandValidator()
    {
        RuleFor(v => v.Id).NotEmpty();
        RuleFor(v => v.Name).NotEmpty().MaximumLength(100);
        RuleFor(v => v.ColorTag).NotEmpty().MaximumLength(20);
        RuleFor(v => v.Frequency).IsInEnum();
    }
}

public class UpdateHabitCommandHandler : IRequestHandler<UpdateHabitCommand, Result>
{
    private readonly IRepository<Habit> _habitRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public UpdateHabitCommandHandler(
        IRepository<Habit> habitRepository, 
        IUnitOfWork unitOfWork, 
        ICurrentUserService currentUserService)
    {
        _habitRepository = habitRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(UpdateHabitCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
            return Result.Fail("Unauthorized");

        var habit = await _habitRepository.GetByIdAsync(request.Id, cancellationToken);

        if (habit == null || habit.UserId != _currentUserService.UserId)
            return Result.Fail("Habit not found or access denied.");

        habit.Update(request.Name, request.Description, request.ColorTag, request.Frequency, request.CustomDays);

        _habitRepository.Update(habit);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
