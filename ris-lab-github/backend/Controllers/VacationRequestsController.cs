using Microsoft.AspNetCore.Mvc;
using RisVacationPlanning.Backend.Auth;
using RisVacationPlanning.Backend.Dtos;
using RisVacationPlanning.Backend.Models;
using RisVacationPlanning.Backend.Services;

namespace RisVacationPlanning.Backend.Controllers;

[ApiController]
[Route("api/vacation-requests")]
public sealed class VacationRequestsController : ControllerBase
{
    private static readonly HashSet<string> AllowedStatuses =
        ["New", "InProgress", "Closed", "Cancelled"];

    private readonly IVacationRequestService _service;
    private readonly IAuthContextProvider _authContextProvider;
    private readonly ILogger<VacationRequestsController> _logger;

    public VacationRequestsController(
        IVacationRequestService service,
        IAuthContextProvider authContextProvider,
        ILogger<VacationRequestsController> logger)
    {
        _service = service;
        _authContextProvider = authContextProvider;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VacationRequestResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<VacationRequestResponse>>> GetAll()
    {
        var auth = await _authContextProvider.GetAsync();
        if (!auth.IsAuthenticated)
            return Unauthorized401();

        var items = await _service.GetAllAsync();
        return Ok(items.Select(ToResponse).ToList());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(VacationRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VacationRequestResponse>> GetById(int id)
    {
        var auth = await _authContextProvider.GetAsync();
        if (!auth.IsAuthenticated)
            return Unauthorized401();

        var item = await _service.GetByIdAsync(id);

        return item is null
            ? NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Заявка не найдена."
            })
            : Ok(ToResponse(item));
    }

    /// <summary>
    /// Создание заявки. По матрице ролей — только кадровый специалист
    /// (HRSpecialist): гость получает 401, остальные роли — 403.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(VacationRequestResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<VacationRequestResponse>> Create(
        [FromBody] CreateVacationRequest request)
    {
        var auth = await _authContextProvider.GetAsync();

        if (!auth.IsAuthenticated)
            return Unauthorized401();

        if (!auth.IsHrSpecialist)
            return Forbidden403(
                "Создавать заявки может только кадровый специалист (HRSpecialist).");

        try
        {
            // Автор записи — вошедший пользователь, а не константа.
            var item = await _service.CreateAsync(
                auth.User!.Id, request.Title, request.SiteId, request.Description);

            return CreatedAtAction(
                nameof(GetById),
                new { id = item.Id },
                ToResponse(item));
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("site"))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Указанный участок не существует.",
                Detail = "Передайте siteId существующего участка из справочника."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                "CreateVacationRequest failed; siteId={SiteId}; error={ErrorType}",
                request.SiteId, ex.GetType().Name);

            return Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Не удалось создать заявку.",
                detail: "На сервере произошла непредвиденная ошибка. Повторите попытку позже.");
        }
    }

    /// <summary>
    /// Назначение ответственного. По матрице ролей — только кадровый
    /// специалист; гость — 401, остальные роли — 403.
    /// </summary>
    [HttpPatch("{id:int}/assignee")]
    [ProducesResponseType(typeof(VacationRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VacationRequestResponse>> Assign(
        int id, [FromBody] AssignVacationRequest request)
    {
        var auth = await _authContextProvider.GetAsync();

        if (!auth.IsAuthenticated)
            return Unauthorized401();

        if (!auth.IsHrSpecialist)
            return Forbidden403(
                "Назначать ответственного может только кадровый специалист (HRSpecialist).");

        // Назначить можно только ответственного за планирование (Planner).
        var assignee = await _service.GetAssigneeCandidateAsync(request.AssigneeUserId);
        if (assignee is null)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Нельзя назначить этого пользователя.",
                Detail = "Исполнителем может быть только пользователь с ролью Planner."
            });
        }

        var item = await _service.AssignAsync(id, request.AssigneeUserId);

        return item is null
            ? NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Заявка не найдена."
            })
            : Ok(ToResponse(item));
    }

    /// <summary>
    /// Изменение статуса. По матрице ролей и ТЗ (ФТ-10): только назначенный
    /// исполнитель меняет статус своей заявки; чужая запись — 403.
    /// </summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(VacationRequestResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<VacationRequestResponse>> ChangeStatus(
        int id, [FromBody] ChangeVacationRequestStatus request)
    {
        var auth = await _authContextProvider.GetAsync();

        if (!auth.IsAuthenticated)
            return Unauthorized401();

        if (!AllowedStatuses.Contains(request.Status))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Недопустимый статус.",
                Detail = "Допустимые значения: New, InProgress, Closed, Cancelled."
            });
        }

        var item = await _service.GetByIdAsync(id);

        if (item is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Заявка не найдена."
            });
        }

        // Ключевая проверка ЛР11: чужой исполнитель не двигает чужую запись.
        if (!auth.IsPlanner || item.AssigneeUserId != auth.User!.Id)
        {
            return Forbidden403(
                "Менять статус может только ответственный за планирование (Planner), " +
                "которому назначена эта заявка.");
        }

        var (updated, conflict) = await _service.ChangeStatusAsync(id, request.Status);

        if (updated is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Заявка не найдена."
            });
        }

        if (conflict is not null)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Нарушено правило процесса.",
                Detail = conflict
            });
        }

        return Ok(ToResponse(updated));
    }

    private UnauthorizedObjectResult Unauthorized401() => Unauthorized(new ProblemDetails
    {
        Status = StatusCodes.Status401Unauthorized,
        Title = "Требуется вход в систему."
    });

    private ObjectResult Forbidden403(string detail) => Problem(
        statusCode: StatusCodes.Status403Forbidden,
        title: "Недостаточно прав.",
        detail: detail);

    private static VacationRequestResponse ToResponse(VacationRequest item) =>
        new(
            item.Id,
            item.Number,
            item.Title,
            item.SiteId,
            item.Description,
            item.Status,
            item.CreatedByUserId,
            item.AssigneeUserId,
            item.CreatedAt
        );
}
