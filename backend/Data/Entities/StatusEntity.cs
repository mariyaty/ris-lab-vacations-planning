namespace RisVacationPlanning.Backend.Data.Entities;

/// <summary>Справочник статусов заявки.</summary>
public sealed class StatusEntity
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}
