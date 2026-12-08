using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;
using Movie.Data.Data;

namespace Movie.Data.Repositiories
{
    public class VideoMovieRepository : IVideoMovieRepository
    {
        private readonly MovieApiCleanContext _context;
        public VideoMovieRepository(MovieApiCleanContext context)
        {
            this._context = context;
        }

        public void Add(VideoMovie movie)
        {
            _context.Movie.AddAsync(movie);
        }

        public async Task<bool> AnyAsync()
        {
            return await _context.Movie.AnyAsync();
        }

        public async Task<IEnumerable<VideoMovie>> GetAllAsync()
        {
            return await _context.Movie.ToListAsync();
        }

        public async Task<VideoMovie> GetAsync(int id)
        {
            return await _context.Movie.FindAsync(id);
        }

        public void Remove(VideoMovie movie)
        {
            _context.Movie.Remove(movie);
        }

        public void Update(VideoMovie movie)
        {
            _context.Movie.Update(movie);
        }
    }
}
