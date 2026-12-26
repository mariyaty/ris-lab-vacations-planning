namespace RisVacationPlanning.Backend.Auth;

/// <summary>
/// Названия ролей пользователей системы. Совпадают с кодами
/// справочника roles в PostgreSQL (db/seed.sql) и матрицей ролей docs/role-matrix.md.
/// </summary>
public static class Roles
{
    /// <summary>Кадровый специалист: создаёт заявки и назначает исполнителя.</summary>
    public const string HrSpecialist = "HRSpecialist";

    /// <summary>Ответственный за планирование: меняет статус назначенных ему заявок.</summary>
    public const string Planner = "Planner";

    /// <summary>Руководитель: только просмотр списка заявок.</summary>
    public const string Manager = "Manager";

    public static readonly IReadOnlyList<string> All =
        [HrSpecialist, Planner, Manager];
}
