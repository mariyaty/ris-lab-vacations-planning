namespace RisVacationPlanning.Backend.Dtos;

/// <summary>
/// Ответ маршрутов аутентификации. Пароль и его хэш никогда не включаются.
/// </summary>
public sealed record AuthResponse(
    int Id,
    string Login,
    string FullName,
    string Role
);
