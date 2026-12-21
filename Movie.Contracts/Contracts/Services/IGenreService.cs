using Movie.Core.Entities;

namespace Movie.Contracts.Contracts.Services
{
    public interface IGenreService
    {
        Task<IEnumerable<Genre>> GetAllAsync();
        Task<Genre> GetAsync(int id);
        Task<bool> AnyAsync();
        Task<bool> GenreExists(int id);
        Task Add(Genre genre);
        Task Update(Genre genre);
        Task Remove(Genre genre);
    }
}
