using StudentManagement.DataAccess;
using StudentManagement.Domain.Models;
namespace StudentManagement.Business;
public interface IStudentService
{
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken);
    Task<Student?> GetByIdAsync(string studentId, CancellationToken cancellationToken);
    Task<bool> CreateAsync(StudentRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(string studentId, StudentRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(string studentId, CancellationToken cancellationToken);
}
public sealed class StudentService(IStudentRepository repository) : IStudentService
{
    public Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken) => repository.GetAllAsync(cancellationToken);
    public Task<Student?> GetByIdAsync(string studentId, CancellationToken cancellationToken) => repository.GetByIdAsync(studentId, cancellationToken);
    public Task<bool> CreateAsync(StudentRequest request, CancellationToken cancellationToken) => repository.AddAsync(ToStudent(request), cancellationToken);
    public Task<bool> UpdateAsync(string studentId, StudentRequest request, CancellationToken cancellationToken) => repository.UpdateAsync(ToStudent(request with { StudentId = studentId }), cancellationToken);
    public Task<bool> DeleteAsync(string studentId, CancellationToken cancellationToken) => repository.DeleteAsync(studentId, cancellationToken);
    private static Student ToStudent(StudentRequest request) => new() { StudentId = request.StudentId.Trim(), Name = request.Name.Trim(), Email = request.Email.Trim(), Class = request.Class.Trim() };
}
