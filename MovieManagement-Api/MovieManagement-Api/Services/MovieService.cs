using Microsoft.EntityFrameworkCore;
using MovieManagement_Api.Models;

namespace MovieManagement_Api.Services
{
    public class MovieService : IMovieService
    {
        private readonly MovieDBContext _context;

        public MovieService(MovieDBContext context)
        {
            _context = context;
        }

        public async Task<List<Movie>> GetAllMovies()
        {
            var movies = await _context.Movies.AsNoTracking().ToListAsync();
            return movies;
        }

        public async Task<Movie?> GetMovieById(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            return movie;
        }

        public async Task<Movie> CreateMovie(Movie movie)
        {
            movie.MovieId = 0;
            movie.CreatedDate = DateTime.UtcNow;
            movie.UpdatedDate = DateTime.UtcNow;

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();

            return movie;
        }

        public async Task<Movie?> UpdateMovie(int id, Movie movie)
        {
            var existingMovie = await _context.Movies.FindAsync(id);

            if (existingMovie == null)
            {
                return null;
            }

            existingMovie.MovieName = movie.MovieName;
            existingMovie.Actors = movie.Actors;
            existingMovie.Actresses = movie.Actresses;
            existingMovie.Director = movie.Director;
            existingMovie.Producer = movie.Producer;
            existingMovie.ReleaseDate = movie.ReleaseDate;
            existingMovie.Description = movie.Description;
            existingMovie.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existingMovie;
        }

        public async Task<bool> DeleteMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return false;   
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
