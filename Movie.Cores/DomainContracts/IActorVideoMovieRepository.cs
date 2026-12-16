using Movie.Core.Entities;

namespace Movie.Core.DomainContracts
{
    public interface IActorVideoMovieRepository
    {
        Task<IEnumerable<ActorVideoMovie>> GetAllAsync();
        Task<bool> AnyAsync();
    }
}
