namespace Movie.Core.DomainContracts
{
    public interface IUnitOfWork
    {
        IVideoMovieRepository MovieRepository { get; }
        IReviewRepository ReviewRepository { get; }
        IActorRepository ActorRepository { get; }
        Task CompleteAsync();
        void CancelAsync();
    }
}
