// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Application/Features/Auth/Queries/LoginQuery.cs

using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentResults;
using FluentValidation;
using HabitTracker.Application.Common.Interfaces;
using HabitTracker.Domain.Entities;
using HabitTracker.Domain.Interfaces;
using HabitTracker.Shared.DTOs.Auth;
using MediatR;

namespace HabitTracker.Application.Features.Auth.Queries;

public record LoginQuery(string Email, string Password) : IRequest<Result<AuthResponse>>;

public class LoginQueryValidator : AbstractValidator<LoginQuery>
{
    public LoginQueryValidator()
    {
        RuleFor(v => v.Email).NotEmpty().EmailAddress();
        RuleFor(v => v.Password).NotEmpty();
    }
}

public class LoginQueryHandler : IRequestHandler<LoginQuery, Result<AuthResponse>>
{
    private readonly IRepository<User> _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginQueryHandler(IRepository<User> userRepository, IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<Result<AuthResponse>> Handle(LoginQuery request, CancellationToken cancellationToken)
    {
        var users = await _userRepository.FindAsync(u => u.Email == request.Email, cancellationToken);
        var user = users.FirstOrDefault();

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return Result.Fail("Invalid email or password.");
        }

        var token = _jwtTokenGenerator.GenerateToken(user);
        
        return Result.Ok(new AuthResponse(token, user.Email, user.FullName));
    }
}
