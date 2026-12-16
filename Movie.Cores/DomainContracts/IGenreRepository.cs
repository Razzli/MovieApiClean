using Movie.Core.Entities;

namespace Movie.Core.DomainContracts
{
    public interface IGenreRepository
    {
        Task<IEnumerable<Genre>> GetAllAsync();
        Task<Genre> GetAsync(int id);
        Task<bool> AnyAsync();
        void Add(Genre review);
        void Update(Genre review);
        void Remove(Genre review);
    }
}
