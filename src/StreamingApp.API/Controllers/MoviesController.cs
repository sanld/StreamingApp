using Microsoft.AspNetCore.Mvc;
using StreamingApp.Application.DTOs;
using StreamingApp.Application.Services;

namespace StreamingApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedMovieDto>> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _movieService.GetAllMoviesAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<ActionResult<PaginatedMovieDto>> Search([FromQuery] string keyword, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _movieService.SearchMoviesAsync(keyword, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovieDto>> GetById(Guid id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null) return NotFound();
            return Ok(movie);
        }

        [HttpPost]
        public async Task<ActionResult<MovieDto>> Create([FromBody] CreateMovieDto createDto)
        {
            var movie = await _movieService.CreateMovieAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MovieDto>> Update(Guid id, [FromBody] UpdateMovieDto updateDto)
        {
            try
            {
                var movie = await _movieService.UpdateMovieAsync(id, updateDto);
                return Ok(movie);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _movieService.DeleteMovieAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
