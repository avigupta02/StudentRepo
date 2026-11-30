using System.ComponentModel.DataAnnotations;
namespace StudentManagement.Business;
public sealed record StudentRequest
{
    [Required, StringLength(64)] public string StudentId { get; init; } = string.Empty;
    [Required, StringLength(200)] public string Name { get; init; } = string.Empty;
    [Required, EmailAddress, StringLength(320)] public string Email { get; init; } = string.Empty;
    [Required, StringLength(100)] public string Class { get; init; } = string.Empty;
}
