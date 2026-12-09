using Movie.Contracts.Contracts;

namespace Movie.Services.Services
{
    public class ServiceManager(IVideoMovieService videoMovieService, IReviewService reviewService,
        IActorService actorService) : IServiceManager
    {
        public IVideoMovieService VideoMovieService => videoMovieService;

        public IReviewService ReviewService => reviewService;

        public IActorService ActorService => actorService;
    }
}
