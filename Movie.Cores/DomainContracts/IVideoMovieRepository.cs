using Movie.Core.Entities;

namespace Movie.Core.DomainContracts
{
    public interface IVideoMovieRepository
    {
        Task<IEnumerable<VideoMovie>> GetAllAsync();
        Task<VideoMovie> GetAsync(int id);
        Task<bool> AnyAsync();
        void Add(VideoMovie movie);
        void Update(VideoMovie movie);
        void Remove(VideoMovie movie);
    }
}
