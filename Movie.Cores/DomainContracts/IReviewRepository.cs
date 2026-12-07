using Movie.Core.Entities;

namespace Movie.Core.DomainContracts
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetAllAsync();
        Task<Review> GetAsync(int id);
        Task<bool> AnyAsync();
        void Add(Review review);
        void Update(Review review);
        void Remove(Review review);
    }
}
