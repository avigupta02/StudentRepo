using StudentManagement.Domain.Models;
namespace StudentManagement.DataAccess;
public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken);
    Task<Student?> GetByIdAsync(string studentId, CancellationToken cancellationToken);
    Task<bool> AddAsync(Student student, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Student student, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(string studentId, CancellationToken cancellationToken);
}
