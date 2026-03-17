using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IProgressBookService
{
    Task<List<ProgressBook>> GetProgressBooksAsync();
    Task<ProgressBook?> GetProgressBookByIdAsync(int id);
    Task UpdateProgressBookAsync(int id,ProgressBook progressBook);
    Task AddProgressBookAsync(ProgressBook progressBook);
}
