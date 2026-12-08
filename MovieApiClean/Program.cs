
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Data.Data;
using Movie.Data.Repositiories;

namespace MovieApiClean
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("MovieApiCleanContext") ?? throw new InvalidOperationException("Connection string 'MovieApiCleanContext' not found.");

            builder.Services.AddDbContext<MovieApiCleanContext>(options => options.UseSqlServer(connectionString));

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Adds repositories to the container
            builder.Services.AddScoped< IVideoMovieRepository, VideoMovieRepository > ();
            builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
            builder.Services.AddScoped<IActorRepository, ActorRepository>();

            // Registers the unit of work
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
