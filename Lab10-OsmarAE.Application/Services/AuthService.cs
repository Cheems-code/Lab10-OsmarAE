using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Lab10_OsmarAE.Application.Features.Users;
using Lab10_OsmarAE.Application.Features.Users.Commands.Register;
using Lab10_OsmarAE.Application.Features.Users.Queries.Login;
using Lab10_OsmarAE.Application.Interfaces;
using Lab10_OsmarAE.Domain.Entities;
using Lab10_OsmarAE.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Lab10_OsmarAE.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    public async Task<AuthenticationResult> RegisterAsync(RegisterUserCommand command)
    {
        if (await _unitOfWork.Users.GetUserByUsernameAsync(command.Username) is not null)
        {
            throw new ApplicationException("El nombre de usuario ya está en uso.");
        }
        if (await _unitOfWork.Users.GetUserByEmailAsync(command.Email) is not null)
        {
            throw new ApplicationException("El correo electrónico ya está registrado.");
        }

        //Hashear la contraseña
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(command.Password);

        //Crear la entidad de Dominio
        var user = new User(command.Username, command.Email, passwordHash);

        //Guardar en la base de datos
        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        //Generar token y devolver resultado
        var token = GenerateJwtToken(user);
        return new AuthenticationResult { UserId = user.UserId, Username = user.Username, Email = user.Email, Token = token };
    }

    public async Task<AuthenticationResult> LoginAsync(LoginUserQuery query)
    {
        //Buscar al usuario CON SUS ROLES
        var user = await _unitOfWork.Users.GetUserWithRolesAsync(query.Username); // <-- CAMBIO AQUÍ
        if (user is null)
        {
            throw new ApplicationException("Credenciales inválidas.");
        }

        //Verificar la contraseña
        var isPasswordValid = BCrypt.Net.BCrypt.Verify(query.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            throw new ApplicationException("Credenciales inválidas.");
        }

        //Generar token y devolver resultado
        var token = GenerateJwtToken(user);
        return new AuthenticationResult { UserId = user.UserId, Username = user.Username, Email = user.Email, Token = token };
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Name, user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (user.UserRoles != null)
        {
            foreach (var userRole in user.UserRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, userRole.Role.RoleName));
            }
        }

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims, 
            expires: DateTime.UtcNow.AddMinutes(1000),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}