using Domain.Entities;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController(IStudentService service, ILogger<StudentsController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetStudents()
    {
        logger.LogInformation("GET /api/students — запрос на получение всех студентов");
        var students = await service.GetStudentsAsync();
        logger.LogInformation("GET /api/students — возвращено {Count} студентов", students.Count);
        return Ok(students);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetStudentById(int id)
    {
        logger.LogInformation("GET /api/students/{Id} — поиск студента", id);
        var student = await service.GetStudentByIdAsync(id);
        if (student == null)
        {
            logger.LogWarning("GET /api/students/{Id} — студент не найден", id);
            return NotFound($"Студент с Id={id} не найден");
        }
        return Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> CreateStudent(Student student)
    {
        logger.LogInformation("POST /api/students — создание студента: {FirstName} {LastName}", student.FirstName, student.LastName);
        await service.CreateStudentAsync(student);
        logger.LogInformation("POST /api/students — студент успешно создан");
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(int id, Student student)
    {
        logger.LogInformation("PUT /api/students/{Id} — обновление студента", id);
        await service.UpdateStudentAsync(id, student);
        logger.LogInformation("PUT /api/students/{Id} — студент успешно обновлён", id);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        logger.LogInformation("DELETE /api/students/{Id} — удаление студента", id);
        await service.DeleteStudentAsync(id);
        logger.LogInformation("DELETE /api/students/{Id} — студент успешно удалён", id);
        return Ok();
    }
}
