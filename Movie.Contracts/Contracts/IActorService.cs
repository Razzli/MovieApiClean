using Movie.Core.DomainContracts;
using Movie.Core.Entities;

namespace Movie.Contracts.Contracts
{
    public interface IActorService
    {
        Task<IEnumerable<Actor>> GetAllAsync();
        Task<Actor> GetAsync(int id);
        Task<IEnumerable<Actor>> GetMovieActors(int movieId);
        Task<bool> AnyAsync();
        Task<bool> ActorExists(int id);
        void Add(Actor actor);
        void Update(Actor actor);
        void Remove(Actor actor);

    }
}
