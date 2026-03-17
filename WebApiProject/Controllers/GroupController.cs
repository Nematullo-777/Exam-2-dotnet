using Domain.Entities;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers;

[ApiController]
[Route("api/groups")]
public class GroupController(IGroupService service, ILogger<GroupController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetGroups()
    {
        logger.LogInformation("GET /api/groups — запрос на получение всех групп");
        var groups = await service.GetGroupsAsync();
        logger.LogInformation("GET /api/groups — возвращено {Count} групп", groups.Count);
        return Ok(groups);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetGroupById(int id)
    {
        logger.LogInformation("GET /api/groups/{Id} — поиск группы", id);
        var group = await service.GetGroupByIdAsync(id);
        if (group == null)
        {
            logger.LogWarning("GET /api/groups/{Id} — группа не найдена", id);
            return NotFound($"Группа с Id={id} не найдена");
        }
        return Ok(group);
    }

    [HttpPost]
    public async Task<IActionResult> CreateGroup(Group group)
    {
        logger.LogInformation("POST /api/groups — создание группы: {Name}", group.Name);
        await service.CreateGroupAsync(group);
        logger.LogInformation("POST /api/groups — группа успешно создана");
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateGroup(int id, Group group)
    {
        logger.LogInformation("PUT /api/groups/{Id} — обновление группы", id);
        await service.UpdateGroupAsync(id, group);
        logger.LogInformation("PUT /api/groups/{Id} — группа успешно обновлена", id);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGroup(int id)
    {
        logger.LogInformation("DELETE /api/groups/{Id} — удаление группы", id);
        await service.DeleteGroupAsync(id);
        logger.LogInformation("DELETE /api/groups/{Id} — группа успешно удалена", id);
        return Ok();
    }
}
