using Microsoft.AspNetCore.Mvc;
using WebApplication2.Contracts.Auth;
using WebApplication2.Services;

namespace WebApplication2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly InMemoryStore _store;
    private readonly PasswordService _passwordService;
    private readonly JwtTokenService _jwtTokenService;

    public AuthController(InMemoryStore store, PasswordService passwordService, JwtTokenService jwtTokenService)
    {
        _store = store;
        _passwordService = passwordService;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("register")]
    public ActionResult<AuthResponse> Register(RegisterRequest request)
    {
        if (_store.UsernameExists(request.Username))
        {
            return Conflict(new { message = "Username already exists." });
        }

        var (hash, salt) = _passwordService.HashPassword(request.Password);
        var user = _store.AddUser(request.Username, hash, salt, request.Role);
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(user);

        return Ok(new AuthResponse
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc
        });
    }

    [HttpPost("login")]
    public ActionResult<AuthResponse> Login(LoginRequest request)
    {
        var user = _store.GetUserByUsername(request.Username);
        if (user is null || !_passwordService.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt))
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(user);
        return Ok(new AuthResponse
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc
        });
    }
}
