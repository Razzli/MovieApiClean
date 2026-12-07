using Movie.Core.DomainContracts;

namespace Movie.Data.Repositiories
{
    public class UnitOfWork(MovieApiContext context, IVideoMovieRepository movieRepository, IReviewRepository reviewRepository,
        IActorRepository actorRepository) : IUnitOfWork
    {

        public IVideoMovieRepository MovieRepository => movieRepository;

        public IReviewRepository ReviewRepository => reviewRepository;

        public IActorRepository ActorRepository => actorRepository;

        public async Task CompleteAsync()
        {
            await context.SaveChangesAsync();
        }

        public async void CancelAsync()
        {
            context.ChangeTracker.Clear();
        }
    }
}
