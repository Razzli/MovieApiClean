using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;
using Movie.Data.Data;

namespace Movie.Data.Repositiories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly MovieApiCleanContext _context;
        public GenreRepository(MovieApiCleanContext context)
        {
            this._context = context;
        }
        public void Add(Genre review)
        {
            _context.Add(review);
        }

        public async Task<bool> AnyAsync()
        {
            return await _context.Genre.AnyAsync();
        }

        public async Task<IEnumerable<Genre>> GetAllAsync()
        {
            return await _context.Genre.ToListAsync();
        }

        public async Task<Genre> GetAsync(int id)
        {
            return await _context.Genre.FindAsync(id);
        }

        public void Remove(Genre review)
        {
            _context.Remove(review);
        }

        public void Update(Genre review)
        {
            _context.Update(review);
        }
    }
}
