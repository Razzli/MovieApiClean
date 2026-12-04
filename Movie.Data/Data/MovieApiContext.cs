using Microsoft.EntityFrameworkCore;
using Movie.Core.Entities;

public class MovieApiContext(DbContextOptions<MovieApiContext> options) : DbContext(options)
{
    public DbSet<VideoMovie> Movie { get; set; } = default!;
    public DbSet<Actor> Actor { get; set; } = default!;
    public DbSet<Review> Review { get; set; } = default!;
}
