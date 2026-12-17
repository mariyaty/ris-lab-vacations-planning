namespace RisVacationPlanning.Backend.Data.Entities;

public sealed class UserEntity
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    public ICollection<VacationRequestEntity> CreatedRequests { get; set; }
        = new List<VacationRequestEntity>();

    public ICollection<VacationRequestEntity> AssignedRequests { get; set; }
        = new List<VacationRequestEntity>();
}