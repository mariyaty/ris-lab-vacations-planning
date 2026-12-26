using Microsoft.EntityFrameworkCore;
using RisVacationPlanning.Backend.Data;
using RisVacationPlanning.Backend.Data.Entities;
using RisVacationPlanning.Backend.Models;

namespace RisVacationPlanning.Backend.Services;

public sealed class VacationRequestService : IVacationRequestService
{
    private readonly ApplicationDataContext _db;

    public VacationRequestService(ApplicationDataContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<VacationRequest>> GetAllAsync()
    {
        var entities = await _db.VacationRequests
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .ToListAsync();

        return entities.Select(ToModel).ToList();
    }

    public async Task<VacationRequest?> GetByIdAsync(int id)
    {
        var entity = await _db.VacationRequests
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return entity is null ? null : ToModel(entity);
    }

    public async Task<VacationRequest> CreateAsync(
        int createdByUserId, string title, int siteId, string description)
    {
        // Участок обязан существовать: иначе FK не даст сохранить строку,
        // поэтому проверяем до вставки и даём понятную ошибку.
        var siteExists = await _db.Sites.AnyAsync(x => x.Id == siteId);
        if (!siteExists)
        {
            throw new InvalidOperationException(
                "site does not exist: " + siteId);
        }

        // Получаем следующий ID непосредственно из последовательности PostgreSQL.
        var nextId = await _db.Database
            .SqlQueryRaw<long>(
                "SELECT nextval(pg_get_serial_sequence('vacation_requests', 'id')) AS \"Value\"")
            .SingleAsync();

        var id = checked((int)nextId);

        var entity = new VacationRequestEntity
        {
            Id = id,
            Number = $"VR-{id:00000}",
            Title = title.Trim(),
            SiteId = siteId,
            Description = description.Trim(),
            StatusRef = await _db.Statuses.SingleAsync(x => x.Code == "New"),
            CreatedByUserId = createdByUserId,
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow
        };

        _db.VacationRequests.Add(entity);
        await _db.SaveChangesAsync();

        return ToModel(entity);
    }

    public async Task<VacationRequest?> AssignAsync(int id, int assigneeUserId)
    {
        var entity = await _db.VacationRequests
            .FirstOrDefaultAsync(x => x.Id == id);

        if (entity is null)
            return null;

        var userExists = await _db.Users
            .AnyAsync(x => x.Id == assigneeUserId);

        if (!userExists)
            return null;

        entity.AssigneeUserId = assigneeUserId;

        await _db.SaveChangesAsync();

        return ToModel(entity);
    }

    public async Task<(VacationRequest? Item, string? Conflict)> ChangeStatusAsync(
        int id, string status)
    {
        var entity = await _db.VacationRequests
            .FirstOrDefaultAsync(x => x.Id == id);

        if (entity is null)
            return (null, null);

        if (status == "InProgress" && entity.AssigneeUserId is null)
        {
            return (
                ToModel(entity),
                "Нельзя перевести заявку в статус «В работе» без назначенного исполнителя."
            );
        }

        entity.StatusRef = await _db.Statuses.SingleAsync(x => x.Code == status);

        await _db.SaveChangesAsync();

        return (ToModel(entity), null);
    }

    public async Task<UserEntity?> GetAssigneeCandidateAsync(int userId) =>
        await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId && x.RoleRef.Code == "Planner");

    private static VacationRequest ToModel(VacationRequestEntity entity) =>
        new(
            entity.Id,
            entity.Number,
            entity.Title,
            entity.SiteId,
            entity.Description,
            entity.Status,
            entity.CreatedByUserId,
            entity.AssigneeUserId,
            entity.CreatedAt
        );
}
