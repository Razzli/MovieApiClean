namespace Movie.Core.Entities
{
    public class Genre
    {
        private int _id;
        private string _name = string.Empty;
        private int _maxActors;
        private int _maxBudget;

        public Genre(string name, int maxActors, int maxBudget)
        {
            Name = name;
            MaxActors = maxActors;
            MaxBudget = maxBudget;
        }

        public int Id { get => _id; set => _id = value; }
        public string Name { get => _name; set => _name = value; }
        public int MaxActors { get => _maxActors; set => _maxActors = value; }
        public int MaxBudget { get => _maxBudget; set => _maxBudget = value; }
        public ICollection<VideoMovie> Movies { get; set; } = new List<VideoMovie>();
    }
}
