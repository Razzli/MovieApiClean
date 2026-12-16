using Movie.Contracts.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;

namespace Movie.Services.Services
{
    public class VideoMovieService : IVideoMovieService
    {
        private readonly IUnitOfWork _unitOfWork;
        public VideoMovieService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public void Add(VideoMovie movie)
        {
            _unitOfWork.MovieRepository.Add(movie);
            _unitOfWork.CompleteAsync();
        }

        public async Task<bool> AnyAsync()
        {
            return await _unitOfWork.MovieRepository.AnyAsync();
        }

        public async Task<IEnumerable<VideoMovie>> GetAllAsync()
        {
            return await _unitOfWork.MovieRepository.GetAllAsync();
        }

        public async Task<VideoMovie> GetAsync(int id)
        {
            return await _unitOfWork.MovieRepository.GetAsync(id);
        }

        public async Task<bool> VideoMovieExists(int id)
        {
            return (await _unitOfWork.MovieRepository.GetAllAsync()).Any(e => e.Id == id);
        }
        
        public void AddActor(VideoMovie movie, Actor actor)
        {
            movie.Actors.Add(actor);
            _unitOfWork.CompleteAsync();
        }

        public void Remove(VideoMovie movie)
        {
            _unitOfWork.MovieRepository.Remove(movie);
            _unitOfWork.CompleteAsync();
        }

        public void Update(VideoMovie movie)
        {
            _unitOfWork.MovieRepository.Update(movie);
            _unitOfWork.CompleteAsync();
        }
    }
}
