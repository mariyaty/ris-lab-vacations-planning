using RisVacationPlanning.Backend.Auth;
using RisVacationPlanning.Backend.Data.Entities;

namespace RisVacationPlanning.Backend.Auth;

/// <summary>
/// Итог проверки cookie аутентификации для текущего запроса.
/// </summary>
public sealed class AuthContext
{
    public bool IsAuthenticated => User is not null;

    public UserEntity? User { get; init; }

    public bool IsInRole(string role) => User?.Role == role;

    public bool IsHrSpecialist => IsInRole(Roles.HrSpecialist);

    public bool IsPlanner => IsInRole(Roles.Planner);

    public static AuthContext Anonymous() => new();
}
