using Domain.Entities;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers;

[ApiController]
[Route("api/studentgroup")]
public class StudentGroupController(IStudentGroupService service, ILogger<StudentGroupController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetStudentGroups()
    {
        logger.LogInformation("GET /api/studentgroup — запрос на получение всех связей студент-группа");
        var studentGroups = await service.GetStudentGroupsAsync();
        logger.LogInformation("GET /api/studentgroup — возвращено {Count} записей", studentGroups.Count);
        return Ok(studentGroups);
    }

    [HttpPost]
    public async Task<IActionResult> AddStudentGroup(int studentId, int groupId)
    {
        logger.LogInformation("POST /api/studentgroup — добавление студента Id={StudentId} в группу Id={GroupId}", studentId, groupId);
        await service.AddStudentToGroupAsync(studentId, groupId);
        logger.LogInformation("POST /api/studentgroup — студент успешно добавлен в группу");
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudentGroup(int id)
    {
        logger.LogInformation("DELETE /api/studentgroup/{Id} — удаление связи студент-группа", id);
        await service.DeleteStudentGroupAsync(id);
        logger.LogInformation("DELETE /api/studentgroup/{Id} — связь успешно удалена", id);
        return Ok();
    }
}
