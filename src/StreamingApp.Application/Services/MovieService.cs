using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using StreamingApp.Application.DTOs;
using StreamingApp.Domain.Entities;
using StreamingApp.Domain.Interfaces;

namespace StreamingApp.Application.Services
{
    public interface IMovieService
    {
        Task<MovieDto?> GetMovieByIdAsync(Guid id);
        Task<PaginatedMovieDto> GetAllMoviesAsync(int pageNumber, int pageSize);
        Task<PaginatedMovieDto> SearchMoviesAsync(string keyword, int pageNumber, int pageSize);
        Task<MovieDto> CreateMovieAsync(CreateMovieDto createDto);
        Task<MovieDto> UpdateMovieAsync(Guid id, UpdateMovieDto updateDto);
        Task<bool> DeleteMovieAsync(Guid id);
    }

    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _repository;
        private readonly IMapper _mapper;

        public MovieService(IMovieRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<MovieDto?> GetMovieByIdAsync(Guid id)
        {
            var movie = await _repository.GetByIdAsync(id);
            return _mapper.Map<MovieDto>(movie);
        }

        public async Task<PaginatedMovieDto> GetAllMoviesAsync(int pageNumber, int pageSize)
        {
            var movies = await _repository.GetAllAsync(pageNumber, pageSize);
            var totalCount = await _repository.CountAsync();

            return new PaginatedMovieDto
            {
                Items = _mapper.Map<IEnumerable<MovieDto>>(movies),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PaginatedMovieDto> SearchMoviesAsync(string keyword, int pageNumber, int pageSize)
        {
            var movies = await _repository.SearchAsync(keyword, pageNumber, pageSize);
            var totalCount = await _repository.CountAsync(keyword);

            return new PaginatedMovieDto
            {
                Items = _mapper.Map<IEnumerable<MovieDto>>(movies),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<MovieDto> CreateMovieAsync(CreateMovieDto createDto)
        {
            var movie = _mapper.Map<Movie>(createDto);
            movie.Id = Guid.NewGuid();
            movie.CreatedAt = DateTime.UtcNow;
            
            var createdMovie = await _repository.AddAsync(movie);
            return _mapper.Map<MovieDto>(createdMovie);
        }

        public async Task<MovieDto> UpdateMovieAsync(Guid id, UpdateMovieDto updateDto)
        {
            var existingMovie = await _repository.GetByIdAsync(id);
            if (existingMovie == null)
            {
                throw new Exception("Movie not found");
            }

            _mapper.Map(updateDto, existingMovie);
            existingMovie.UpdatedAt = DateTime.UtcNow;

            var updatedMovie = await _repository.UpdateAsync(existingMovie);
            return _mapper.Map<MovieDto>(updatedMovie);
        }

        public async Task<bool> DeleteMovieAsync(Guid id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
