using Movie.Contracts.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;

namespace Movie.Services.Services
{
    public class ReviewService : IReviewService
    {
        private IUnitOfWork _unitOfWork;
        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public void Add(Review review)
        {
            _unitOfWork.ReviewRepository.Add(review);
            _unitOfWork.CompleteAsync();
        }

        public async Task<bool> AnyAsync()
        {
            return await _unitOfWork.ReviewRepository.AnyAsync();
        }

        public async Task<IEnumerable<Review>> GetAllAsync()
        {
            return await _unitOfWork.ReviewRepository.GetAllAsync();
        }

        public async Task<Review> GetAsync(int id)
        {
            return await _unitOfWork.ReviewRepository.GetAsync(id);
        }

        public async Task<bool> ReviewExists(int id)
        {
            return (await _unitOfWork.ReviewRepository.GetAllAsync()).Any(e => e.Id == id);
        }

        public void Remove(Review review)
        {
            _unitOfWork.ReviewRepository.Remove(review);
            _unitOfWork.CompleteAsync();
        }

        public void Update(Review review)
        {
            _unitOfWork.ReviewRepository.Update(review);
            _unitOfWork.CompleteAsync();
        }
    }
}
