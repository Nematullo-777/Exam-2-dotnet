using System;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Interface;

public interface IGroupService
{
    Task<List<Group>> GetGroupsAsync();
    Task<Group?> GetGroupByIdAsync(int id);
    Task CreateGroupAsync(Group group);
    Task UpdateGroupAsync(int id,Group group);
    Task DeleteGroupAsync(int id);
}
