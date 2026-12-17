namespace RisVacationPlanning.Backend.Data.Entities;

public sealed class SiteEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<VacationRequestEntity> VacationRequests { get; set; }
        = new List<VacationRequestEntity>();
}
