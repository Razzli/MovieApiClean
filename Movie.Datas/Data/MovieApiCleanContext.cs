using Microsoft.EntityFrameworkCore;
using Movie.Core.Entities;

namespace Movie.Data.Data;
public class MovieApiCleanContext(DbContextOptions<MovieApiCleanContext> options) : DbContext(options)
{
    public DbSet<VideoMovie> Movie { get; set; } = default!;
    public DbSet<Actor> Actor { get; set; } = default!;
    public DbSet<Review> Review { get; set; } = default!;
    public DbSet<MovieDetails> MovieDetails { get; set; } = default!;
    public DbSet<Genre> Genre { get; set; } = default!;
    public DbSet<ActorVideoMovie> ActorVideoMovie { get; set; } = default!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VideoMovie>()
            .HasMany(e => e.Actors)
            .WithMany(e => e.Movies)
            .UsingEntity<ActorVideoMovie>();
    }
}
