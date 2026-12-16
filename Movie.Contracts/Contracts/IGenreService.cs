using Movie.Core.Entities;

namespace Movie.Contracts.Contracts
{
    public interface IGenreService
    {
        Task<IEnumerable<Genre>> GetAllAsync();
        Task<Genre> GetAsync(int id);
        Task<bool> AnyAsync();
        Task<bool> GenreExists(int id);
        void Add(Genre genre);
        void Update(Genre genre);
        void Remove(Genre genre);
    }
}
