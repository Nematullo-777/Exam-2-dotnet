using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class GroupService : IGroupService
{
    private readonly DataContext _context;
    private readonly ILogger<GroupService> _logger;

    public GroupService(DataContext context, ILogger<GroupService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task CreateGroupAsync(Group group)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            if (group.StartDate >= group.EndDate)
            {
                _logger.LogWarning("Ошибка создания группы: StartDate ({Start}) должна быть меньше EndDate ({End})", group.StartDate, group.EndDate);
                return;
            }

            var sql = @"insert into groups(name,startdate,enddate,createddate)
                    values(@Name,@StartDate,@EndDate,now())";

            await connection.ExecuteAsync(sql, group);
            _logger.LogInformation("Группа '{Name}' успешно создана", group.Name);
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            return;
        }

    }

    public async Task DeleteGroupAsync(int id)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "delete  from groups where Id=@Id";
            await connection.ExecuteAsync(sql, new { Id = id });
            _logger.LogInformation("Группа с Id={Id} удалена", id);
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            return;
        }

    }

    public async Task<Group?> GetGroupByIdAsync(int id)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "select * from groups where Id=@Id";
            var group = await connection.QueryFirstOrDefaultAsync<Group>(sql, new { Id = id });

            if (group == null)
                _logger.LogWarning("Группа с Id={Id} не найдена в базе данных", id);

            return group;
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            return null;
        }

    }

    public async Task<List<Group>> GetGroupsAsync()
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "select * from groups";
            var groups = (await connection.QueryAsync<Group>(sql)).ToList();
            _logger.LogInformation("Получено {Count} групп из базы данных", groups.Count);
            return groups;
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task UpdateGroupAsync(int id, Group group)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "update groups set Name=@Name, StartDate=@StartDate, EndDate=@EndDate where Id=@Id";
            await connection.ExecuteAsync(sql, new { group.Name, group.StartDate, group.EndDate, Id = id });
            _logger.LogInformation("Группа с Id={Id} обновлена", id);
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }
}
