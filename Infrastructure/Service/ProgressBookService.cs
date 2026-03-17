using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class ProgressBookService : IProgressBookService
{
    private readonly DataContext _context;
    private readonly ILogger<ProgressBookService> _logger;

    public ProgressBookService(DataContext context, ILogger<ProgressBookService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task AddProgressBookAsync(ProgressBook progress)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            // task-1
            var studentExists = await connection.ExecuteScalarAsync<int>(
                "select count(*) from students where id=@StudentId",
                new { progress.StudentId });

            if (studentExists == 0)
            {
                _logger.LogWarning("Студент с Id={StudentId} не существует", progress.StudentId);
                return;
            }

            // task-2
            var inGroup = await connection.ExecuteScalarAsync<int>(
                @"select count(*) 
              from studentgroups 
              where studentid=@StudentId and groupid=@GroupId",
                new { progress.StudentId, progress.GroupId });

            if (inGroup == 0)
            {
                _logger.LogWarning("Студент Id={StudentId} не состоит в группе Id={GroupId}", progress.StudentId, progress.GroupId);
                return;
            }

            // task-3
            var hasTimeTable = await connection.ExecuteScalarAsync<int>(
                "select count(*) from timetable where groupid=@GroupId",
                new { progress.GroupId });

            if (hasTimeTable == 0)
            {
                _logger.LogWarning("У группы Id={GroupId} нет расписания", progress.GroupId);
                return;
            }

            // task-4
            if (progress.Grade < 1 || progress.Grade > 5)
            {
                _logger.LogWarning("Некорректная оценка: {Grade}. Оценка должна быть от 1 до 5", progress.Grade);
            }

            // task-5
            if (progress.LateMinutes < 0 || progress.LateMinutes > 120)
            {
                _logger.LogWarning("Некорректное количество минут опоздания: {LateMinutes}. Должно быть от 0 до 120", progress.LateMinutes);
            }

            var sql = @"insert into progressbook
        (grade,studentid,isattended,date,groupid,notes,lateminutes)
        values(@Grade,@StudentId,@IsAttended,@Date,@GroupId,@Notes,@LateMinutes)";

            await connection.ExecuteAsync(sql, progress);
            _logger.LogInformation("Запись в журнал успешно добавлена для студента Id={StudentId}", progress.StudentId);
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task<List<ProgressBook>> GetProgressBooksAsync()
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "select * from ProgressBook";
            var result = (await connection.QueryAsync<ProgressBook>(sql)).ToList();
            _logger.LogInformation("Получено {Count} записей из журнала", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task<ProgressBook?> GetProgressBookByIdAsync(int id)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "select * from ProgressBook where Id = @Id";
            var book = await connection.QueryFirstOrDefaultAsync<ProgressBook>(sql, new { Id = id });

            if (book == null)
                _logger.LogWarning("Запись журнала с Id={Id} не найдена", id);

            return book;
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task UpdateProgressBookAsync(int id, ProgressBook progressBook)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "update ProgressBook set Grade = @Grade, StudentId = @StudentId, IsAttended = @IsAttended, Date = @Date, GroupId = @GroupId, Notes = @Notes, LateMinutes = @LateMinutes, UpdateByUserId = @UpdateByUserId where Id = @Id";

            await connection.ExecuteAsync(sql, new
            {
                Id = id,
                progressBook.Grade,
                progressBook.StudentId,
                progressBook.IsAttended,
                progressBook.Date,
                progressBook.GroupId,
                progressBook.Notes,
                progressBook.LateMinutes,
                progressBook.UpdateByUserId
            });
            _logger.LogInformation("Запись журнала с Id={Id} успешно обновлена", id);
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }
}
