using Lab10_OsmarAE.Application.Features.Users;
using Lab10_OsmarAE.Application.Features.Users.Commands.Register;
using Lab10_OsmarAE.Application.Features.Users.Queries.Login;

namespace Lab10_OsmarAE.Application.Interfaces;

public interface IAuthService
{
    Task<AuthenticationResult> RegisterAsync(RegisterUserCommand command);
    Task<AuthenticationResult> LoginAsync(LoginUserQuery query);
}