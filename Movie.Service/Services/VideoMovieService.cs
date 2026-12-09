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

        public void Remove(VideoMovie movie)
        {
            _unitOfWork.MovieRepository.Remove(movie);
        }

        public void Update(VideoMovie movie)
        {
            _unitOfWork.MovieRepository.Update(movie);
        }
    }
}
