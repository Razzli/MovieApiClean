using Movie.Core.DomainContracts;
using Movie.Data.Data;

namespace Movie.Data.Repositiories
{
    public class UnitOfWork(MovieApiCleanContext context, IVideoMovieRepository movieRepository, IReviewRepository reviewRepository,
        IActorRepository actorRepository, IMovieDetailsRepository movieDetailsRepository, IGenreRepository genreRepository,
        IActorVideoMovieRepository actorVideoMovieRepository) : IUnitOfWork
    {

        public IVideoMovieRepository MovieRepository => movieRepository;

        public IReviewRepository ReviewRepository => reviewRepository;

        public IActorRepository ActorRepository => actorRepository;
        public IMovieDetailsRepository MovieDetailsRepository => movieDetailsRepository;
        public IGenreRepository GenreRepository => genreRepository;
        public IActorVideoMovieRepository ActorVideoMovieRepository => actorVideoMovieRepository;

        public async Task CompleteAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
