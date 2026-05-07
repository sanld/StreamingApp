using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StreamingApp.Domain.Entities;
using StreamingApp.Domain.Interfaces;
using StreamingApp.Infrastructure.Data;

namespace StreamingApp.Infrastructure.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly ApplicationDbContext _context;

        public MovieRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Movie?> GetByIdAsync(Guid id)
        {
            return await _context.Movies.FindAsync(id);
        }

        public async Task<IEnumerable<Movie>> GetAllAsync(int pageNumber, int pageSize)
        {
            return await _context.Movies
                .OrderByDescending(m => m.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> SearchAsync(string keyword, int pageNumber, int pageSize)
        {
            var query = _context.Movies.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(m => 
                    m.Title.Contains(keyword) || 
                    (m.Description != null && m.Description.Contains(keyword)) ||
                    (m.Genre != null && m.Genre.Contains(keyword)) ||
                    (m.Director != null && m.Director.Contains(keyword)) ||
                    (m.Actors != null && m.Actors.Contains(keyword))
                );
            }

            return await query
                .OrderByDescending(m => m.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Movie> AddAsync(Movie movie)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task<Movie> UpdateAsync(Movie movie)
        {
            _context.Entry(movie).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return false;

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountAsync(string? keyword = null)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return await _context.Movies.CountAsync();
            }

            return await _context.Movies.CountAsync(m => 
                m.Title.Contains(keyword) || 
                (m.Description != null && m.Description.Contains(keyword)) ||
                (m.Genre != null && m.Genre.Contains(keyword))
            );
        }
    }
}
