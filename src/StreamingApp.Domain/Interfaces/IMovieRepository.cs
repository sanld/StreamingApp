using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StreamingApp.Domain.Entities;

namespace StreamingApp.Domain.Interfaces
{
    public interface IMovieRepository
    {
        Task<Movie?> GetByIdAsync(Guid id);
        Task<IEnumerable<Movie>> GetAllAsync(int pageNumber, int pageSize);
        Task<IEnumerable<Movie>> SearchAsync(string keyword, int pageNumber, int pageSize);
        Task<Movie> AddAsync(Movie movie);
        Task<Movie> UpdateAsync(Movie movie);
        Task<bool> DeleteAsync(Guid id);
        Task<int> CountAsync(string? keyword = null);
    }
}
