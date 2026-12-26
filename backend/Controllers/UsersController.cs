using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RisVacationPlanning.Backend.Auth;
using RisVacationPlanning.Backend.Data;

namespace RisVacationPlanning.Backend.Controllers;

/// <summary>
/// Справочник пользователей: нужен кадровому специалисту для выбора
/// ответственного при назначении. Доступен только вошедшим.
/// </summary>
[ApiController]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly ApplicationDataContext _db;

    public UsersController(ApplicationDataContext db)
    {
        _db = db;
    }

    public sealed record UserItem(int Id, string FullName, string Login, string Role);

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserItem>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<UserItem>>> GetAll()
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

        var users = await _db.Users.AsNoTracking()
            .OrderBy(x => x.Id)
            .Select(x => new UserItem(x.Id, x.FullName, x.Login, x.RoleRef.Code))
            .ToListAsync();

        return Ok(users);
    }
}
