using Movie.Core.Entities;

namespace Movie.Contracts.Contracts.Services
{
    public interface IMovieDetailsService
    {
        Task<IEnumerable<MovieDetails>> GetAllAsync();
        Task<MovieDetails> GetAsync(int movieId);
        Task<bool> AnyAsync();
        Task<bool> MovieDetailsExist(int id);
        Task Add(MovieDetails movieDetails);
        Task Update(MovieDetails movieDetails);
        Task Remove(MovieDetails movieDetails);
    }
}
