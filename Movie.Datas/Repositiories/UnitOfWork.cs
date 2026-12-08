using Movie.Core.DomainContracts;
using Movie.Data.Data;

namespace Movie.Data.Repositiories
{
    public class UnitOfWork(MovieApiCleanContext context, IVideoMovieRepository movieRepository, IReviewRepository reviewRepository,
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
