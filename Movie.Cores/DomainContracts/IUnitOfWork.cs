namespace Movie.Core.DomainContracts
{
    public interface IUnitOfWork
    {
        IVideoMovieRepository MovieRepository { get; }
        IReviewRepository ReviewRepository { get; }
        IActorRepository ActorRepository { get; }
        IMovieDetailsRepository MovieDetailsRepository { get; }
        IGenreRepository GenreRepository { get; }
        IActorVideoMovieRepository ActorVideoMovieRepository { get; }
        Task CompleteAsync();
    }
}
