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
        }

        public Task<bool> AnyAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Review>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Review> GetAsync(int id)
        {
            throw new NotImplementedException();
        }

        public void Remove(Review review)
        {
            _unitOfWork.ReviewRepository.Remove(review);
        }

        public void Update(Review review)
        {
            _unitOfWork.ReviewRepository.Update(review);
        }
    }
}
