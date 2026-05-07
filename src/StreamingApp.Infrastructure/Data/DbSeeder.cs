using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StreamingApp.Domain.Entities;

namespace StreamingApp.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (await context.Movies.AnyAsync()) return;

            var movies = new[]
            {
                new Movie
                {
                    Id = Guid.NewGuid(),
                    Title = "Avatar: The Way of Water",
                    Description = "Jake Sully lives with his newfound family formed on the extrasolar moon Pandora. Once a familiar threat returns to finish what was previously started, Jake must work with Neytiri and the army of the Na'vi race to protect their home.",
                    Director = "James Cameron",
                    ReleaseYear = 2022,
                    Rating = 7.6m,
                    Genre = "Sci-Fi, Action",
                    Actors = "Sam Worthington, Zoe Saldana, Sigourney Weaver",
                    DurationMinutes = 192,
                    PosterUrl = "https://image.tmdb.org/t/p/w500/t6Sna4vYvS6OxS1oNfbZWeYjnS8.jpg",
                    VideoUrl = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4",
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                },
                new Movie
                {
                    Id = Guid.NewGuid(),
                    Title = "Oppenheimer",
                    Description = "The story of American scientist, J. Robert Oppenheimer, and his role in the development of the atomic bomb.",
                    Director = "Christopher Nolan",
                    ReleaseYear = 2023,
                    Rating = 8.4m,
                    Genre = "Drama, Biography, History",
                    Actors = "Cillian Murphy, Emily Blunt, Matt Damon",
                    DurationMinutes = 180,
                    PosterUrl = "https://image.tmdb.org/t/p/w500/8Gxv0sYPkpW3VdhSjzqSjLfehqm.jpg",
                    VideoUrl = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ElephantsDream.mp4",
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                },
                new Movie
                {
                    Id = Guid.NewGuid(),
                    Title = "Interstellar",
                    Description = "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.",
                    Director = "Christopher Nolan",
                    ReleaseYear = 2014,
                    Rating = 8.7m,
                    Genre = "Sci-Fi, Adventure, Drama",
                    Actors = "Matthew McConaughey, Anne Hathaway, Jessica Chastain",
                    DurationMinutes = 169,
                    PosterUrl = "https://image.tmdb.org/t/p/w500/gEU2QniE6EwfVDxCzs25asSSTr7.jpg",
                    VideoUrl = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ForBiggerBlazes.mp4",
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                }
            };

            await context.Movies.AddRangeAsync(movies);
            await context.SaveChangesAsync();
        }
    }
}
