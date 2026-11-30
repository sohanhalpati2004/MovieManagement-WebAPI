using MovieManagement_Api.Models;

namespace MovieManagement_Api.Services
{
    public interface IMovieService
    {
        Task<List<Movie>> GetAllMovies();
        Task<Movie?> GetMovieById(int id);
        Task<Movie> CreateMovie(Movie movie);
        Task<Movie?> UpdateMovie(int id, Movie movie);
        Task<bool> DeleteMovie(int id);
    }
}
