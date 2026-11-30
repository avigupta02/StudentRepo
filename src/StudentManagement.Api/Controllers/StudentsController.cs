using Microsoft.AspNetCore.Mvc;
using StudentManagement.Business;
using StudentManagement.Domain.Models;
namespace StudentManagement.Api.Controllers;
[ApiController]
[Route("api/students")]
public sealed class StudentsController(IStudentService service, ILogger<StudentsController> logger) : ControllerBase
{
    [HttpGet] public Task<IReadOnlyList<Student>> GetAll(CancellationToken cancellationToken) => service.GetAllAsync(cancellationToken);
    [HttpGet("{studentId}")] public async Task<ActionResult<Student>> GetById(string studentId, CancellationToken cancellationToken) { var student = await service.GetByIdAsync(studentId, cancellationToken); return student is null ? NotFound() : Ok(student); }
    [HttpPost] public async Task<ActionResult<Student>> Create(StudentRequest request, CancellationToken cancellationToken) { var created = await service.CreateAsync(request, cancellationToken); if (!created) return Conflict(new { message = "A student with this StudentID already exists." }); logger.LogInformation("Created student {StudentId}", request.StudentId); return CreatedAtAction(nameof(GetById), new { studentId = request.StudentId }, await service.GetByIdAsync(request.StudentId, cancellationToken)); }
    [HttpPut("{studentId}")] public async Task<ActionResult<Student>> Update(string studentId, StudentRequest request, CancellationToken cancellationToken) { var updated = await service.UpdateAsync(studentId, request, cancellationToken); if (!updated) return NotFound(); logger.LogInformation("Updated student {StudentId}", studentId); return Ok(await service.GetByIdAsync(studentId, cancellationToken)); }
    [HttpDelete("{studentId}")] public async Task<IActionResult> Delete(string studentId, CancellationToken cancellationToken) { if (!await service.DeleteAsync(studentId, cancellationToken)) return NotFound(); logger.LogInformation("Deleted student {StudentId}", studentId); return NoContent(); }
}
