using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;
using Movie.Data.Data;

namespace Movie.Data.Repositiories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly MovieApiCleanContext _context;

        public ReviewRepository(MovieApiCleanContext context)
        {
            this._context = context;
        }

        public void Add(Review review)
        {
            _context.Review.AddAsync(review);
        }

        public async Task<bool> AnyAsync()
        {
            return await _context.Review.AnyAsync();
        }

        public async Task<IEnumerable<Review>> GetAllAsync()
        {
            return await _context.Review.ToListAsync();
        }

        public async Task<Review> GetAsync(int id)
        {
            return await _context.Review.FindAsync(id);
        }

        public void Remove(Review review)
        {
            _context.Review.Remove(review);
        }

        public void Update(Review review)
        {
            _context.Review.Update(review);
        }
    }
}
