using Domain.Entities;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApiProject.Controllers;

[ApiController]
[Route("api/progressbook")]
public class ProgressBookController(IProgressBookService service, ILogger<ProgressBookController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetProgressBooks()
    {
        logger.LogInformation("GET /api/progressbook — запрос на получение всех записей");
        var books = await service.GetProgressBooksAsync();
        logger.LogInformation("GET /api/progressbook — возвращено {Count} записей", books.Count);
        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProgressBookById(int id)
    {
        logger.LogInformation("GET /api/progressbook/{Id} — поиск записи", id);
        var book = await service.GetProgressBookByIdAsync(id);
        if (book == null)
        {
            logger.LogWarning("GET /api/progressbook/{Id} — запись не найдена", id);
            return NotFound($"Запись с Id={id} не найдена");
        }
        return Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> AddProgressBook(ProgressBook progressBook)
    {
        logger.LogInformation("POST /api/progressbook — добавление записи для студента Id={StudentId}", progressBook.StudentId);
        await service.AddProgressBookAsync(progressBook);
        logger.LogInformation("POST /api/progressbook — запись успешно добавлена");
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProgressBook(int id, ProgressBook progressBook)
    {
        logger.LogInformation("PUT /api/progressbook/{Id} — обновление записи", id);
        await service.UpdateProgressBookAsync(id, progressBook);
        logger.LogInformation("PUT /api/progressbook/{Id} — запись успешно обновлена", id);
        return Ok();
    }
}
