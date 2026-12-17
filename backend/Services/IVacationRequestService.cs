using RisVacationPlanning.Backend.Data.Entities;
using RisVacationPlanning.Backend.Models;

namespace RisVacationPlanning.Backend.Services;

public interface IVacationRequestService
{
    Task<IReadOnlyList<VacationRequest>> GetAllAsync();

    Task<VacationRequest?> GetByIdAsync(int id);

    Task<VacationRequest> CreateAsync(
        int createdByUserId, string title, int siteId, string description);

    Task<VacationRequest?> AssignAsync(int id, int assigneeUserId);

    Task<(VacationRequest? Item, string? Conflict)> ChangeStatusAsync(
        int id, string status);

    /// <summary>
    /// Возвращает кандидата на назначение, если он существует и имеет
    /// роль Planner. Иначе — null (контроллер ответит 400).
    /// </summary>
    Task<UserEntity?> GetAssigneeCandidateAsync(int userId);
}
