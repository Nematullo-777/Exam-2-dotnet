using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Service;

public class StudentService : IStudentService
{
    private readonly DataContext _context;
    private readonly ILogger<StudentService> _logger;

    public StudentService(DataContext context, ILogger<StudentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Student>> GetStudentsAsync()
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "select * from Students";
            var students = (await connection.QueryAsync<Student>(sql)).ToList();
            _logger.LogInformation("Получено {Count} студентов из базы данных", students.Count);
            return students;
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "select * from students where @id = Id";
            var student = await connection.QueryFirstOrDefaultAsync<Student>(sql, new { Id = id });

            if (student == null)
                _logger.LogWarning("Студент с Id={Id} не найден в базе данных", id);

            return student;
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task CreateStudentAsync(Student student)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = @"insert into Students(FirstName,LastName,Phone,Email,CreatedDate)
                    values(@FirstName,@LastName,@Phone,@Email,now())";

            await connection.ExecuteAsync(sql, student);
            _logger.LogInformation("Студент '{FirstName} {LastName}' успешно создан", student.FirstName, student.LastName);
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task UpdateStudentAsync(int id, Student student)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = @"update Students set
                    FirstName=@FirstName,
                    LastName=@LastName,
                    Phone=@Phone,
                    Email=@Email
                    where Id=@Id";

            await connection.ExecuteAsync(sql, new { student.FirstName, student.LastName, student.Phone, student.Email, Id = id });
            _logger.LogInformation("Студент с Id={Id} успешно обновлён", id);
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }

    public async Task DeleteStudentAsync(int id)
    {
        try
        {
            using var connection = _context.GetConnection();
            connection.Open();

            var sql = "delete from Students where Id=@Id";
            await connection.ExecuteAsync(sql, new { Id = id });
            _logger.LogInformation("Студент с Id={Id} удалён", id);
        }
        catch (Exception ex)
        {
            Console.WriteLine("error in : " + (ex));
            throw;
        }

    }
}
