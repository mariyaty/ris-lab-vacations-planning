namespace RisVacationPlanning.Backend.Data.Entities;

public sealed class VacationRequestEntity
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int SiteId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int StatusId { get; set; }
    public StatusEntity StatusRef { get; set; } = null!;

    /// <summary>Код статуса из справочника (в таблице заявок не хранится).</summary>
    public string Status => StatusRef.Code;
    public DateTime CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }

    public SiteEntity Site { get; set; } = null!;
    public UserEntity CreatedByUser { get; set; } = null!;
    public UserEntity? AssigneeUser { get; set; }
}