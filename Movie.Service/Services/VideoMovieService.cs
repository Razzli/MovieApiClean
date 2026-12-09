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

        public Task<bool> AnyAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<VideoMovie>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<VideoMovie> GetAsync(int id)
        {
            throw new NotImplementedException();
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
