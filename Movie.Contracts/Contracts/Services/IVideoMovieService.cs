using Movie.Core.Entities;

namespace Movie.Contracts.Contracts.Services
{
    public interface IVideoMovieService
    {
        Task<IEnumerable<VideoMovie>> GetAllAsync();
        Task<VideoMovie> GetAsync(int id);
        Task<bool> AnyAsync();
        Task<bool> VideoMovieExists(int id);
        Task AddActor(VideoMovie movie, Actor actor);
        Task Add(VideoMovie movie);
        Task Update(VideoMovie movie);
        Task Remove(VideoMovie movie);
    }
}
