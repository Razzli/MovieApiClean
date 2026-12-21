using Movie.Core.DomainContracts;
using Movie.Core.Entities;

namespace Movie.Contracts.Contracts.Services
{
    public interface IActorService
    {
        Task<IEnumerable<Actor>> GetAllAsync();
        Task<Actor> GetAsync(int id);
        Task<IEnumerable<Actor>> GetMovieActors(int movieId);
        Task<bool> AnyAsync();
        Task<bool> ActorExists(int id);
        Task Add(Actor actor);
        Task Update(Actor actor);
        Task Remove(Actor actor);

    }
}
