using System.ComponentModel.DataAnnotations;

namespace RisVacationPlanning.Backend.Dtos;

public sealed class LoginRequest
{
    [Required]
    public string Login { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}
