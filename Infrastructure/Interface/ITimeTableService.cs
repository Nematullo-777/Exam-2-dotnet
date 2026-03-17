using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface ITimeTableService
{
    Task<List<TimeTable>> GetTimeTablesAsync();
    Task UpdateTimeTableAsync(int id,TimeTable timeTable);
    Task DeleteTimeTableAsync(int id);
    Task AddTimeTableAsync(TimeTable timeTable);
}
