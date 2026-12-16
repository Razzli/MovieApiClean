using Movie.Core.Entities;

namespace Movie.Contracts.Contracts
{
    public interface IMovieDetailsService
    {
        Task<IEnumerable<MovieDetails>> GetAllAsync();
        Task<MovieDetails> GetAsync(int movieId);
        Task<bool> AnyAsync();
        Task<bool> MovieDetailsExist(int id);
        void Add(MovieDetails movieDetails);
        void Update(MovieDetails movieDetails);
        void Remove(MovieDetails movieDetails);
    }
}
