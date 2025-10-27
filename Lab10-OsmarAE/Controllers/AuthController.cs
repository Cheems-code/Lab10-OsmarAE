using Lab10_OsmarAE.Application.Features.Users.Commands.Register;
using Lab10_OsmarAE.Application.Features.Users.Queries.Login;
using Lab10_OsmarAE.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab10_OsmarAE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterUserCommand command)
    {
        try
        {
            var result = await _authService.RegisterAsync(command);
            return Ok(result);
        }
        catch (ApplicationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        
    }

    [HttpPost("login")] 
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login(LoginUserQuery query)
    {
        try
        {
            var result = await _authService.LoginAsync(query);
            return Ok(result);
        }
        catch (ApplicationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}