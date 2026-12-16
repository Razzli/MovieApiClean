
namespace Movie.Core.Entities
{
    public class ActorVideoMovie
    {
        private int _actorId;
        private int _videoMovieId;

        public ActorVideoMovie()
        {

        }

        public int ActorId { get => _actorId; set => _actorId = value; }
        public int VideoMovieId { get => _videoMovieId; set => _videoMovieId = value; }

        public VideoMovie videoMovie { get; set; }
        public Actor actor { get; set; }
    }
}
