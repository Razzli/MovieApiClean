using Movie.Core.Entities;

namespace Movie.Contracts.Contracts.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetAllAsync();
        Task<Review> GetAsync(int id);
        Task<bool> AnyAsync();
        Task<bool> ReviewExists(int id);
        Task Add(Review review);
        Task Update(Review review);
        Task Remove(Review review);
    }
}
