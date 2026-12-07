namespace Movie.Core.Entities
{
    public class VideoMovie
    {
        private int _id;
        private string _title = string.Empty;
        private int _year;
        private int _duration;

        public VideoMovie(string title, int year, int duration)
        {
            Title = title;
            Year = year;
            Duration = duration;
        }

        public int Id { get => _id; set => _id = value; }
        public string Title { get => _title; set => _title = value; }
        public int Year { get => _year; set => _year = value; }
        public int Duration { get => _duration; set => _duration = value; }

        public MovieDetails MovieDetails { get; set; }
        public Genre Genre { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Actor> Actors { get; set; } = new List<Actor>();
    }
}
