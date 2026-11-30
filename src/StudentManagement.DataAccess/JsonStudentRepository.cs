using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StudentManagement.Domain.Models;
namespace StudentManagement.DataAccess;

public sealed class JsonStudentRepository : IStudentRepository
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string _filePath;
    private readonly ILogger<JsonStudentRepository> _logger;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public JsonStudentRepository(IHostEnvironment environment, IConfiguration configuration, ILogger<JsonStudentRepository> logger)
    {
        _filePath = Path.Combine(environment.ContentRootPath, configuration["StudentStore:FilePath"] ?? "App_Data/students.json");
        _logger = logger;
    }

    public Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken) => WithStoreAsync(students => Task.FromResult<IReadOnlyList<Student>>(students.ToList()), cancellationToken);
    public Task<Student?> GetByIdAsync(string studentId, CancellationToken cancellationToken) => WithStoreAsync(students => Task.FromResult(students.SingleOrDefault(x => x.StudentId.Equals(studentId, StringComparison.OrdinalIgnoreCase))), cancellationToken);
    public Task<bool> AddAsync(Student student, CancellationToken cancellationToken) => MutateAsync(students => { if (students.Any(x => x.StudentId.Equals(student.StudentId, StringComparison.OrdinalIgnoreCase))) return false; students.Add(student); return true; }, cancellationToken);
    public Task<bool> UpdateAsync(Student student, CancellationToken cancellationToken) => MutateAsync(students => { var index = students.FindIndex(x => x.StudentId.Equals(student.StudentId, StringComparison.OrdinalIgnoreCase)); if (index < 0) return false; students[index] = student; return true; }, cancellationToken);
    public Task<bool> DeleteAsync(string studentId, CancellationToken cancellationToken) => MutateAsync(students => { var removed = students.RemoveAll(x => x.StudentId.Equals(studentId, StringComparison.OrdinalIgnoreCase)); return removed > 0; }, cancellationToken);

    private async Task<T> WithStoreAsync<T>(Func<List<Student>, Task<T>> action, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try { return await action(await LoadAsync(cancellationToken)); }
        finally { _gate.Release(); }
    }
    private async Task<bool> MutateAsync(Func<List<Student>, bool> mutation, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try { var students = await LoadAsync(cancellationToken); var changed = mutation(students); if (changed) await SaveAsync(students, cancellationToken); return changed; }
        finally { _gate.Release(); }
    }
    private async Task<List<Student>> LoadAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath)) return [];
        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<Student>>(stream, _jsonOptions, cancellationToken) ?? [];
    }
    private async Task SaveAsync(List<Student> students, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var temporaryPath = $"{_filePath}.{Guid.NewGuid():N}.tmp";
        await using (var stream = File.Create(temporaryPath)) await JsonSerializer.SerializeAsync(stream, students, _jsonOptions, cancellationToken);
        File.Move(temporaryPath, _filePath, true);
        _logger.LogInformation("Persisted {StudentCount} student records to JSON storage.", students.Count);
    }
}
