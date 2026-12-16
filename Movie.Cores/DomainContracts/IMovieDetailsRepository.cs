using Movie.Core.Entities;

namespace Movie.Core.DomainContracts
{
    public interface IMovieDetailsRepository
    {
        Task<IEnumerable<MovieDetails>> GetAllAsync();
        Task<MovieDetails> GetAsync(int movieId);
        Task<bool> AnyAsync();
        void Add(MovieDetails movieDetails);
        void Update(MovieDetails movieDetails);
        void Remove(MovieDetails movieDetails);
    }
}
