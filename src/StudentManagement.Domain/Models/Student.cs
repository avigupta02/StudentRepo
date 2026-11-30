namespace StudentManagement.Domain.Models;

public sealed class Student
{
    public required string StudentId { get; init; }
    public required string Name { get; init; }
    public required string Email { get; init; }
    public required string Class { get; init; }
}
