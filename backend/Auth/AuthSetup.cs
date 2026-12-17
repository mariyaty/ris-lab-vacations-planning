using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RisVacationPlanning.Backend.Auth;
using RisVacationPlanning.Backend.Data;

namespace RisVacationPlanning.Backend.Auth;

/// <summary>
/// Регистрация cookie-аутентификации (выбор зафиксирован в README, шаг A ЛР11).
/// Вместо собственной таблицы сессий используется встроенная cookie-сессия
/// ASP.NET Core с шифрованием и защитой данных (Data Protection).
/// </summary>
public static class AuthSetup
{
    public const string AuthCookieName = "vp_session";

    public static void AddCookieAuthentication(
        this IServiceCollection services)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = AuthCookieName;
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                // Swagger/Postman-запросы без перенаправления получают 401,
                // а не редирект 302 на страницу входа.
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
            });

        services.AddAuthorization();
        services.AddHttpContextAccessor();
    }

    /// <summary>
    /// Собирает AuthContext для текущего запроса: сначала из cookie,
    /// затем сверяет, что пользователь по-прежнему существует в базе.
    /// </summary>
    public static async Task<AuthContext> ResolveAuthContextAsync(
        this HttpContext httpContext, ApplicationDataContext db)
    {
        var result = await httpContext.AuthenticateAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        if (!result.Succeeded)
            return AuthContext.Anonymous();

        var idText = result.Principal?.FindFirst(
            ClaimsPrincipalExtensions.UserIdClaimType)?.Value;

        if (!int.TryParse(idText, out var userId))
            return AuthContext.Anonymous();

        var user = await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId);

        return user is null
            ? AuthContext.Anonymous()
            : new AuthContext { User = user };
    }
}
