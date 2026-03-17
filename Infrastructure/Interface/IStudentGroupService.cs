using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IStudentGroupService
{
    Task<List<StudentGroup>> GetStudentGroupsAsync();
    Task DeleteStudentGroupAsync(int id);
    Task AddStudentToGroupAsync(int studentId, int groupId);
}
