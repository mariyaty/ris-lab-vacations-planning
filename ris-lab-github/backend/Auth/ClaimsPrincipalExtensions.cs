using System.Security.Claims;
using RisVacationPlanning.Backend.Data.Entities;

namespace RisVacationPlanning.Backend.Auth;

/// <summary>
/// Расширения для чтения данных аутентификации из ClaimsPrincipal.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public const string UserIdClaimType = "uid";
    public const string RoleClaimType = "role";
    public const string FullNameClaimType = "full_name";

    /// <summary>
    /// Собирает AuthContext из утверждений cookie. Если cookie нет,
    /// утверждения пользователя испорчены или пользователь не найден —
    /// контекст анонимный, и действие требует 401.
    /// </summary>
    public static AuthContext ToAuthContext(
        this ClaimsPrincipal principal,
        Func<int, UserEntity?>? findUser = null)
    {
        var idText = principal.FindFirst(UserIdClaimType)?.Value;

        if (!int.TryParse(idText, out var userId))
            return AuthContext.Anonymous();

        var user = findUser?.Invoke(userId);
        return user is null
            ? AuthContext.Anonymous()
            : new AuthContext { User = user };
    }

    /// <summary>
    /// Утверждения, которые записываются в cookie аутентификации.
    /// Пароль и его хэш в cookie не попадают.
    /// </summary>
    public static IEnumerable<Claim> BuildClaims(UserEntity user)
    {
        yield return new Claim(ClaimTypes.Name, user.Login);
        yield return new Claim(UserIdClaimType, user.Id.ToString());
        yield return new Claim(FullNameClaimType, user.FullName);
        yield return new Claim(RoleClaimType, user.Role);
        yield return new Claim(ClaimTypes.Role, user.Role);
    }
}
