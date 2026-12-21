using Movie.Contracts.Contracts.Services;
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
        public async Task Add(Actor actor)
        {
            _unitOfWork.ActorRepository.Add(actor);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<bool> AnyAsync()
        {
            return await _unitOfWork.ActorRepository.AnyAsync();
        }

        public async Task<IEnumerable<Actor>> GetMovieActors(int movieId)
        {
            List<int> actorsID = (await _unitOfWork.ActorVideoMovieRepository.GetAllAsync())
                .Where(e => e.VideoMovieId == movieId).Select(e => e.ActorId).ToList();
            return (await _unitOfWork.ActorRepository.GetAllAsync()).Where(e => actorsID.Contains(e.Id));
        }

        public async Task<IEnumerable<Actor>> GetAllAsync()
        {
            return await _unitOfWork.ActorRepository.GetAllAsync();
        }

        public async Task<Actor> GetAsync(int id)
        {
            return await _unitOfWork.ActorRepository.GetAsync(id);
        }

        public async Task<bool> ActorExists(int id)
        {
            return (await _unitOfWork.ActorRepository.GetAllAsync()).Any(e => e.Id == id);
        }

        public async Task Remove(Actor actor)
        {
            _unitOfWork.ActorRepository.Remove(actor);
            await _unitOfWork.CompleteAsync();
        }

        public async Task Update(Actor actor)
        {
            _unitOfWork.ActorRepository.UpdateAsync(actor);
            await _unitOfWork.CompleteAsync();
        }
    }
}
