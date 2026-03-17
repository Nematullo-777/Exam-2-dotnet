using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IStudentService
{
    Task<List<Student>> GetStudentsAsync();
    Task<Student?> GetStudentByIdAsync(int id);
    Task CreateStudentAsync(Student student);
    Task UpdateStudentAsync(int id,Student student);
    Task DeleteStudentAsync(int id);
}
