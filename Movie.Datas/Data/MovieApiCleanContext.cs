using Microsoft.EntityFrameworkCore;
using Movie.Core.Entities;

namespace Movie.Data.Data;
public class MovieApiCleanContext(DbContextOptions<MovieApiCleanContext> options) : DbContext(options)
{
    public DbSet<VideoMovie> Movie { get; set; } = default!;
    public DbSet<Actor> Actor { get; set; } = default!;
    public DbSet<Review> Review { get; set; } = default!;
}
