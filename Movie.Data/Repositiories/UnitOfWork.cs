using Movie.Core.DomainContracts;

namespace Movie.Data.Repositiories
{
    public class UnitOfWork : IUnitOfWork
    {
        private MovieApiContext _context;
        public UnitOfWork(MovieApiContext Context)
        {
            this._context = Context;    
        }

        public IMovieRepository Movies => throw new NotImplementedException();

        public IReviewRepository Reviews => throw new NotImplementedException();

        public IActorRepository Actors => throw new NotImplementedException();

        public Task CompleteAsync()
        {
            throw new NotImplementedException();
        }
    }
}
