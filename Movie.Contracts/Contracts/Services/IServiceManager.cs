using Movie.Core.DomainContracts;

namespace Movie.Contracts.Contracts.Services
{
    public interface IServiceManager
    {
        IVideoMovieService VideoMovieService { get; }
        IReviewService ReviewService { get; }
        IActorService ActorService { get; }
        IMovieDetailsService MovieDetailsService { get; }
        IGenreService GenreService { get; }
    }
}
