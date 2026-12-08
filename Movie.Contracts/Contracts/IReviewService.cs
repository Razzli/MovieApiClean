using Movie.Core.Entities;

namespace Movie.Contracts.Contracts
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetAllAsync();
        Task<Review> GetAsync(int id);
        Task<bool> AnyAsync();
        void Add(Review review);
        void Update(Review review);
        void Remove(Review review);
    }
}
