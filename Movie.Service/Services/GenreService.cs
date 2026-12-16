using Movie.Contracts.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;

namespace Movie.Services.Services
{
    public class GenreService : IGenreService
    {
        private readonly IUnitOfWork _unitOfWork;
        public GenreService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public void Add(Genre genre)
        {
            _unitOfWork.GenreRepository.Add(genre);
            _unitOfWork.CompleteAsync();
        }

        public async Task<bool> AnyAsync()
        {
            return await _unitOfWork.GenreRepository.AnyAsync();
        }

        public async Task<bool> GenreExists(int id)
        {
            return (await _unitOfWork.GenreRepository.GetAllAsync()).Any(e => e.Id == id);
        }

        public async Task<IEnumerable<Genre>> GetAllAsync()
        {
            return await _unitOfWork.GenreRepository.GetAllAsync();
        }

        public async Task<Genre> GetAsync(int id)
        {
            return await _unitOfWork.GenreRepository.GetAsync(id);
        }

        public void Remove(Genre genre)
        {
            _unitOfWork.GenreRepository.Remove(genre);
            _unitOfWork.CompleteAsync();
        }

        public void Update(Genre genre)
        {
            _unitOfWork.GenreRepository.Update(genre);
            _unitOfWork.CompleteAsync();
        }
    }
}
