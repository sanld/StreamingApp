using System;

namespace StreamingApp.Domain.Entities
{
    public class Movie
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
        public string VideoUrl { get; set; } = string.Empty; // ← QUAN TRỌNG
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
