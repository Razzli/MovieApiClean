using Movie.Core.Entities;

namespace Movie.Contracts.Contracts
{
    public interface IVideoMovieService
    {
        Task<IEnumerable<VideoMovie>> GetAllAsync();
        Task<VideoMovie> GetAsync(int id);
        Task<bool> AnyAsync();
        Task<bool> VideoMovieExists(int id);
        void AddActor(VideoMovie movie, Actor actor);
        void Add(VideoMovie movie);
        void Update(VideoMovie movie);
        void Remove(VideoMovie movie);
    }
}
