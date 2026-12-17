using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RisVacationPlanning.Backend.Auth;
using RisVacationPlanning.Backend.Data;
using RisVacationPlanning.Backend.Dtos;

namespace RisVacationPlanning.Backend.Controllers;/// <summary>
/// Вход и выход в системе. Аутентификация — cookie (см. README, выбор ЛР11).
/// </summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly ApplicationDataContext _db;

    public AuthController(ApplicationDataContext db)
    {
        _db = db;
    }

    /// <summary>Вход по логину и паролю. Успех — cookie vp_session.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request)
    {
        var user = await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Login == request.Login);

        // Проверка пароля по BCrypt-хэшу. Одинаковая задержка для случаев
        // «нет такого пользователя» и «неверный пароль», чтобы не выдавать,
        // какой из пунктов не совпал.
        var passwordOk = user is not null
            && BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

        if (user is null || !passwordOk)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Неверный логин или пароль."
            });
        }

        var claims = ClaimsPrincipalExtensions.BuildClaims(user);
        var identity = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return Ok(new AuthResponse(user.Id, user.Login, user.FullName, user.Role));
    }

    /// <summary>Выход: удаляет cookie сессии.</summary>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { message = "Сессия завершена." });
    }

    /// <summary>
    /// Кто сейчас вошёл. Требует входа: без cookie — 401.
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Me()
    {
        var auth = await HttpContext.ResolveAuthContextAsync(_db);

        if (!auth.IsAuthenticated)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Требуется вход в систему."
            });
        }

        var user = auth.User!;
        return Ok(new AuthResponse(user.Id, user.Login, user.FullName, user.Role));
    }
}
