using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class StudentGroupService : IStudentGroupService
{
    private readonly DataContext _context;
    private readonly ILogger<StudentGroupService> _logger;

    public StudentGroupService(DataContext context, ILogger<StudentGroupService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<StudentGroup>> GetStudentGroupsAsync()
    {
        try
        {
        using var connection = _context.GetConnection();
        connection.Open();

        var sql = "select * from studentgroups";
        var studentGroups = (await connection.QueryAsync<StudentGroup>(sql)).ToList();
        _logger.LogInformation("Получено {Count} связей студент-группа", studentGroups.Count);
        return studentGroups;            
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task AddStudentToGroupAsync(int studentId, int groupId)
    {
        try
        {
        using var connection = _context.GetConnection();
        connection.Open();

        // Task-8
        var exists = await connection.ExecuteScalarAsync<int>(
            @"select count(*) 
              from studentgroups
              where studentid=@studentId and groupid=@groupId",
            new { studentId, groupId });

        if (exists > 0)
        {
            _logger.LogWarning("Студент Id={StudentId} уже состоит в группе Id={GroupId}", studentId, groupId);
            return;
        }

        var sql = @"insert into studentgroups(studentid,groupid,joineddate)
                    values(@studentId,@groupId,now())";

        await connection.ExecuteAsync(sql, new { studentId, groupId });
        _logger.LogInformation("Студент Id={StudentId} успешно добавлен в группу Id={GroupId}", studentId, groupId);            
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task DeleteStudentGroupAsync(int id)
    {
        try
        {
        using var connection = _context.GetConnection();
        connection.Open();

        var sql = "delete from studentgroups where Id=@Id";
        await connection.ExecuteAsync(sql, new { Id = id });
        _logger.LogInformation("Связь студент-группа с Id={Id} удалена", id);            
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }
}
