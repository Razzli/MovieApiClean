using Movie.Contracts.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;

namespace Movie.Services.Services
{
    public class ActorService : IActorService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ActorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public void Add(Actor actor)
        {
            _unitOfWork.ActorRepository.Add(actor);
        }

        public Task<bool> AnyAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Actor>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Actor> GetAsync(int id)
        {
            throw new NotImplementedException();
        }

        public void Remove(Actor actor)
        {
            _unitOfWork.ActorRepository.Remove(actor);
        }

        public void Update(Actor actor)
        {
            _unitOfWork.ActorRepository.Update(actor);
        }
    }
}
