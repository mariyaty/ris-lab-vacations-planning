namespace RisVacationPlanning.Backend.Data.Entities;

public sealed class UserEntity
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public RoleEntity RoleRef { get; set; } = null!;

    /// <summary>Код роли из справочника (в таблице users не хранится).</summary>
    public string Role => RoleRef.Code;

    public ICollection<VacationRequestEntity> CreatedRequests { get; set; }
        = new List<VacationRequestEntity>();

    public ICollection<VacationRequestEntity> AssignedRequests { get; set; }
        = new List<VacationRequestEntity>();
}