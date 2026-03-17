using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class TimeTaableService : ITimeTableService
{
    private readonly DataContext _context;
    private readonly ILogger<TimeTaableService> _logger;

    public TimeTaableService(DataContext context, ILogger<TimeTaableService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<TimeTable>> GetTimeTablesAsync()
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "select * from timetable";
            var timeTables = (await connection.QueryAsync<TimeTable>(sql)).ToList();
            _logger.LogInformation("Получено {Count} записей расписания", timeTables.Count);
            return timeTables;
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task AddTimeTableAsync(TimeTable table)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            // Task-6
            if (table.FromTime >= table.ToTime)
            {
                _logger.LogWarning("Ошибка расписания: FromTime ({From}) должно быть меньше ToTime ({To})", table.FromTime, table.ToTime);
                return;
            }

            // Task-7
            var exists = await connection.ExecuteScalarAsync<int>(
                @"select count(*) from timetable
              where groupid=@GroupId and dayofweek=@DayOfWeek",
                new { table.GroupId, table.DayOfWeek });

            if (exists > 0)
            {
                _logger.LogWarning("Расписание для группы Id={GroupId} на день {DayOfWeek} уже существует", table.GroupId, table.DayOfWeek);
                return;
            }

            var sql = @"insert into timetable
            (dayofweek,fromtime,totime,groupid,createddate)
            values(@DayOfWeek,@FromTime,@ToTime,@GroupId,now())";

            await connection.ExecuteAsync(sql, table);
            _logger.LogInformation("Расписание для группы Id={GroupId} успешно добавлено", table.GroupId);
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task UpdateTimeTableAsync(int id, TimeTable timeTable)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "update timetable set DayOfWeek=@DayOfWeek, FromTime=@FromTime, ToTime=@ToTime, UpdatedDate=now() where Id=@Id";

            await connection.ExecuteAsync(sql, new
            {
                timeTable.DayOfWeek,
                timeTable.FromTime,
                timeTable.ToTime,
                Id = id
            });
            _logger.LogInformation("Расписание с Id={Id} успешно обновлено", id);
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task DeleteTimeTableAsync(int id)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "delete from timetable where Id=@Id";
            await connection.ExecuteAsync(sql, new { Id = id });
            _logger.LogInformation("Расписание с Id={Id} удалено", id);
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }
}
