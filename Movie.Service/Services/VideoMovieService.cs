using Movie.Contracts.Contracts.Services;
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
        public async Task Add(VideoMovie movie)
        {
            _unitOfWork.MovieRepository.Add(movie);
            await _unitOfWork.CompleteAsync();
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
        
        public async Task AddActor(VideoMovie movie, Actor actor)
        {
            movie.Actors.Add(actor);
            await _unitOfWork.CompleteAsync();
        }

        public async Task Remove(VideoMovie movie)
        {
            MovieDetails details = await _unitOfWork.MovieDetailsRepository.GetAsync(movie.Id);
            _unitOfWork.MovieRepository.Remove(movie);
            _unitOfWork.MovieDetailsRepository.Remove(details);
            await _unitOfWork.CompleteAsync();
        }

        public async Task Update(VideoMovie movie)
        {
            _unitOfWork.MovieRepository.Update(movie);
            await _unitOfWork.CompleteAsync();
        }
    }
}
