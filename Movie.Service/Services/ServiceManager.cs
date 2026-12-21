using Movie.Contracts.Contracts.Services;

namespace Movie.Services.Services
{
    public class ServiceManager(IVideoMovieService videoMovieService, IReviewService reviewService,
        IActorService actorService, IMovieDetailsService movieDetailsService, IGenreService genreService) : IServiceManager
    {
        public IVideoMovieService VideoMovieService => videoMovieService;

        public IReviewService ReviewService => reviewService;

        public IActorService ActorService => actorService;
        public IMovieDetailsService MovieDetailsService => movieDetailsService;
        public IGenreService GenreService => genreService;
    }
}
