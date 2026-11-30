using StudentManagement.Business;
using StudentManagement.DataAccess;
using StudentManagement.Domain.Models;
using Xunit;
namespace StudentManagement.Tests;
public sealed class StudentServiceTests
{
    [Fact] public async Task CreateAsync_AddsValidStudent() { var repository = new FakeRepository(); var service = new StudentService(repository); var created = await service.CreateAsync(new StudentRequest { StudentId = "S1", Name = "Ada", Email = "ada@example.test", Class = "10A" }, default); Assert.True(created); Assert.Equal("Ada", (await service.GetByIdAsync("S1", default))!.Name); }
    [Fact] public async Task CreateAsync_RejectsDuplicateStudentId() { var repository = new FakeRepository(); var service = new StudentService(repository); var request = new StudentRequest { StudentId = "S1", Name = "Ada", Email = "ada@example.test", Class = "10A" }; await service.CreateAsync(request, default); Assert.False(await service.CreateAsync(request, default)); }
    [Fact] public async Task UpdateAsync_ReturnsFalseForUnknownStudent() { var service = new StudentService(new FakeRepository()); Assert.False(await service.UpdateAsync("missing", new StudentRequest { Name = "Ada", Email = "ada@example.test", Class = "10A" }, default)); }
    [Fact] public async Task DeleteAsync_RemovesStudent() { var repository = new FakeRepository(); var service = new StudentService(repository); await service.CreateAsync(new StudentRequest { StudentId = "S1", Name = "Ada", Email = "ada@example.test", Class = "10A" }, default); Assert.True(await service.DeleteAsync("S1", default)); Assert.Null(await service.GetByIdAsync("S1", default)); }
    private sealed class FakeRepository : IStudentRepository { private readonly List<Student> _students = []; public Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken c) => Task.FromResult<IReadOnlyList<Student>>(_students); public Task<Student?> GetByIdAsync(string id, CancellationToken c) => Task.FromResult(_students.SingleOrDefault(x => x.StudentId == id)); public Task<bool> AddAsync(Student s, CancellationToken c) { if (_students.Any(x => x.StudentId == s.StudentId)) return Task.FromResult(false); _students.Add(s); return Task.FromResult(true); } public Task<bool> UpdateAsync(Student s, CancellationToken c) { var i = _students.FindIndex(x => x.StudentId == s.StudentId); if (i < 0) return Task.FromResult(false); _students[i] = s; return Task.FromResult(true); } public Task<bool> DeleteAsync(string id, CancellationToken c) => Task.FromResult(_students.RemoveAll(x => x.StudentId == id) > 0); }
}
