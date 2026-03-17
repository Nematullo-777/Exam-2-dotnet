using Domain.Entities;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers;

[ApiController]
[Route("api/timetables")]
public class TimeTableController(ITimeTableService service, ILogger<TimeTableController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetTimeTables()
    {
        logger.LogInformation("GET /api/timetables — запрос на получение всего расписания");
        var tables = await service.GetTimeTablesAsync();
        logger.LogInformation("GET /api/timetables — возвращено {Count} записей", tables.Count);
        return Ok(tables);
    }

    [HttpPost]
    public async Task<IActionResult> AddTimeTable(TimeTable timeTable)
    {
        logger.LogInformation("POST /api/timetables — добавление расписания для группы Id={GroupId}", timeTable.GroupId);
        await service.AddTimeTableAsync(timeTable);
        logger.LogInformation("POST /api/timetables — расписание успешно добавлено");
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTimeTable(int id, TimeTable timeTable)
    {
        logger.LogInformation("PUT /api/timetables/{Id} — обновление расписания", id);
        await service.UpdateTimeTableAsync(id, timeTable);
        logger.LogInformation("PUT /api/timetables/{Id} — расписание успешно обновлено", id);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTimeTable(int id)
    {
        logger.LogInformation("DELETE /api/timetables/{Id} — удаление расписания", id);
        await service.DeleteTimeTableAsync(id);
        logger.LogInformation("DELETE /api/timetables/{Id} — расписание успешно удалено", id);
        return Ok();
    }
}
