using System;
using System.Collections.Generic;

namespace StreamingApp.Application.DTOs
{
    public class MovieDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Director { get; set; }
        public int? ReleaseYear { get; set; }
        public decimal? Rating { get; set; }
        public string? Genre { get; set; }
        public string? Actors { get; set; }
        public int? DurationMinutes { get; set; }
        public string? PosterUrl { get; set; }
        public string VideoUrl { get; set; } = string.Empty;
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateMovieDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Director { get; set; }
        public int? ReleaseYear { get; set; }
        public decimal? Rating { get; set; }
        public string? Genre { get; set; }
        public string? Actors { get; set; }
        public int? DurationMinutes { get; set; }
        public string? PosterUrl { get; set; }
        public string VideoUrl { get; set; } = string.Empty;
        public string? Status { get; set; }
    }

    public class UpdateMovieDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Director { get; set; }
        public int? ReleaseYear { get; set; }
        public decimal? Rating { get; set; }
        public string? Genre { get; set; }
        public string? Actors { get; set; }
        public int? DurationMinutes { get; set; }
        public string? PosterUrl { get; set; }
        public string VideoUrl { get; set; } = string.Empty;
        public string? Status { get; set; }
    }

    public class PaginatedMovieDto
    {
        public IEnumerable<MovieDto> Items { get; set; } = new List<MovieDto>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
