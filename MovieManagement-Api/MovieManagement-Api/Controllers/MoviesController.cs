
using Microsoft.AspNetCore.Mvc;
using MovieManagement_Api.Models;
using MovieManagement_Api.Services;

namespace MovieManagement_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;
        private readonly ILogger<MoviesController> _logger;

        public MoviesController(IMovieService movieService, ILogger<MoviesController> logger)
        {
            _movieService = movieService;
            _logger = logger;
        }

        [HttpGet("GetAllMovies")]
        public async Task<IActionResult> getAllMovies()
        {
            try
            {
                var movies = await _movieService.GetAllMovies();
                return Ok(movies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving all movies.");
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving movies.",
                    error = ex.Message
                });
            }
        }

        [HttpGet("GetMovieById/{id}")]
        public async Task<IActionResult> getById(int id)
        {
            try
            {
                var movie = await _movieService.GetMovieById(id);

                if (movie == null)
                {
                    return NotFound(new
                    {
                        message = "Movie not found."
                    });
                }

                return Ok(movie);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while retrieving movie with ID: {id}.");
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving the movie.",
                    error = ex.Message
                });
            }
        }

        [HttpPost("SaveMovie")]
        public async Task<IActionResult> SaveMovie(Movie movie)
        {
            try
            {
                var createdMovie = await _movieService.CreateMovie(movie);

                return CreatedAtAction(
                    nameof(getById),
                    new { id = createdMovie.MovieId },
                    createdMovie
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while creating a movie: {movie.MovieName}.");
                return StatusCode(500, new
                {
                    message = "An error occurred while creating the movie.",
                    error = ex.Message
                });
            }
        }

        [HttpPut("UpdateMovie/{id}")]
        public async Task<IActionResult> UpdateMovie(int id, Movie movie)
        {
            try
            {
                var updatedMovie = await _movieService.UpdateMovie(id, movie);

                if (updatedMovie == null)
                {
                    return NotFound(new
                    {
                        message = "Movie not found."
                    });
                }

                return Ok(new
                {
                    message = "Movie updated successfully.",
                    data = updatedMovie
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while updating movie with ID: {id}.");
                return StatusCode(500, new
                {
                    message = "An error occurred while updating the movie.",
                    error = ex.Message
                });
            }
        }

        [HttpDelete("DeleteMovie/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _movieService.DeleteMovie(id);

                if (!deleted)
                {
                    return NotFound(new
                    {
                        message = "Movie not found."
                    });
                }

                return Ok(new
                {
                    message = "Movie deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while deleting movie with ID: {id}.");
                return StatusCode(500, new
                {
                    message = "An error occurred while deleting the movie.",
                    error = ex.Message
                });
            }
        }
    }
}
