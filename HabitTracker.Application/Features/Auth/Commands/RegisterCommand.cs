// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Application/Features/Auth/Commands/RegisterCommand.cs

using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using FluentValidation;
using HabitTracker.Application.Common.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Interfaces;
using MediatR;

namespace HabitTracker.Application.Features.Auth.Commands;

public record RegisterCommand(string Email, string FullName, string Password) : IRequest<Result>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(v => v.Email).NotEmpty().EmailAddress();
        RuleFor(v => v.FullName).NotEmpty().MaximumLength(100);
        RuleFor(v => v.Password).NotEmpty().MinimumLength(6);
    }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result>
{
    private readonly IRepository<User> _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterCommandHandler(IRepository<User> userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUsers = await _userRepository.FindAsync(u => u.Email == request.Email, cancellationToken);
        if (existingUsers.Count > 0)
        {
            return Result.Fail("Email is already in use.");
        }

        // Simple hash for demonstration. In production, use BCrypt or ASP.NET Core Identity PasswordHasher
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = User.Create(request.Email, request.FullName, passwordHash);

        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
