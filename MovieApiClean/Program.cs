using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Movie.Contracts.Contracts.Services;
using Movie.Core.DomainContracts;
using Movie.Data.Data;
using Movie.Data.Data.Seed;
using Movie.Data.Repositiories;
using Movie.Services.Services;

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
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
            });
            builder.Services.AddProblemDetails();

            //Adds services to the container
            builder.Services.AddScoped<IVideoMovieService, VideoMovieService>();
            builder.Services.AddScoped<IActorService, ActorService>();
            builder.Services.AddScoped<IReviewService, ReviewService>();
            builder.Services.AddScoped<IGenreService, GenreService>();
            builder.Services.AddScoped<IMovieDetailsService,  MovieDetailsService>();

            builder.Services.AddScoped<IServiceManager, ServiceManager>();

            // Adds repositories to the container
            builder.Services.AddScoped< IVideoMovieRepository, VideoMovieRepository > ();
            builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
            builder.Services.AddScoped<IActorRepository, ActorRepository>();
            builder.Services.AddScoped<IGenreRepository, GenreRepository>();
            builder.Services.AddScoped<IMovieDetailsRepository, MovieDetailsRepository>();
            builder.Services.AddScoped<IActorVideoMovieRepository, ActorVideoMovieRepository>();

            // Registers the unit of work
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            var app = builder.Build();
            app.UseExceptionHandler();
            app.UseStatusCodePages();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.UseDeveloperExceptionPage();
            }

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<MovieApiCleanContext>();
                try
                {
                    context.Database.Migrate();
                }
                catch
                {
                    Console.WriteLine("Fel när databasen undersöks");
                }
                DBSeeder.Initialize(context);
            }
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
