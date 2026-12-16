using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;
using Movie.Data.Data;

namespace Movie.Data.Repositiories
{
    public class MovieDetailsRepository : IMovieDetailsRepository
    {
        private readonly MovieApiCleanContext _context;
        public MovieDetailsRepository(MovieApiCleanContext context)
        {
            this._context = context;
        }
        public void Add(MovieDetails movieDetails)
        {
            _context.Add(movieDetails);
        }

        public async Task<bool> AnyAsync()
        {
            return await _context.MovieDetails.AnyAsync();
        }

        public async Task<IEnumerable<MovieDetails>> GetAllAsync()
        {
            return await _context.MovieDetails.ToListAsync();
        }

        public async Task<MovieDetails> GetAsync(int movieId)
        {
            return await _context.MovieDetails.FirstOrDefaultAsync(e => e.MovieID == movieId);
        }

        public void Remove(MovieDetails movieDetails)
        {
            _context.Remove(movieDetails);
        }

        public void Update(MovieDetails movieDetails)
        {
            _context.Update(movieDetails);
        }
    }
}
