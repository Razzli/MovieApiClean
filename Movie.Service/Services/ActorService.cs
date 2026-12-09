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

        public async Task<bool> AnyAsync()
        {
            return await _unitOfWork.ActorRepository.AnyAsync();
        }

        public async Task<IEnumerable<Actor>> GetAllAsync()
        {
            return await _unitOfWork.ActorRepository.GetAllAsync();
        }

        public async Task<Actor> GetAsync(int id)
        {
            return await _unitOfWork.ActorRepository.GetAsync(id);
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
