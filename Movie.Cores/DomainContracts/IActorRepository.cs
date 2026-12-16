using Movie.Core.Entities;

namespace Movie.Core.DomainContracts
{
    public interface IActorRepository
    {
        Task<IEnumerable<Actor>> GetAllAsync();
        Task<Actor> GetAsync(int id);
        Task<bool> AnyAsync();
        void Add(Actor actor);
        void UpdateAsync(Actor actor);
        void Remove(Actor actor);
    }
}
