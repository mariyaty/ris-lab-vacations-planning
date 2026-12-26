namespace RisVacationPlanning.Backend.Data.Entities;

/// <summary>Справочник ролей пользователей.</summary>
public sealed class RoleEntity
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}
