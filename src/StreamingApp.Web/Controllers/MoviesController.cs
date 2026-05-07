using Microsoft.AspNetCore.Mvc;
using StreamingApp.Application.DTOs;
using StreamingApp.Application.Services;

namespace StreamingApp.Web.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        // GET: Movies
        public async Task<IActionResult> Index(string? keyword, int pageNumber = 1, int pageSize = 12)
        {
            PaginatedMovieDto result;
            if (string.IsNullOrEmpty(keyword))
            {
                result = await _movieService.GetAllMoviesAsync(pageNumber, pageSize);
            }
            else
            {
                result = await _movieService.SearchMoviesAsync(keyword, pageNumber, pageSize);
            }

            ViewBag.Keyword = keyword;
            return View(result);
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMovieDto createDto)
        {
            if (ModelState.IsValid)
            {
                await _movieService.CreateMovieAsync(createDto);
                return RedirectToAction(nameof(Index));
            }
            return View(createDto);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var movieDto = await _movieService.GetMovieByIdAsync(id);
            if (movieDto == null) return NotFound();

            var updateDto = new UpdateMovieDto
            {
                Id = movieDto.Id,
                Title = movieDto.Title,
                Description = movieDto.Description,
                Director = movieDto.Director,
                ReleaseYear = movieDto.ReleaseYear,
                Rating = movieDto.Rating,
                Genre = movieDto.Genre,
                Actors = movieDto.Actors,
                DurationMinutes = movieDto.DurationMinutes,
                PosterUrl = movieDto.PosterUrl,
                VideoUrl = movieDto.VideoUrl,
                Status = movieDto.Status
            };

            return View(updateDto);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, UpdateMovieDto updateDto)
        {
            if (id != updateDto.Id) return NotFound();

            if (ModelState.IsValid)
            {
                await _movieService.UpdateMovieAsync(id, updateDto);
                return RedirectToAction(nameof(Index));
            }
            return View(updateDto);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _movieService.DeleteMovieAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
