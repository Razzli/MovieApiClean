using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Contracts.Contracts.Services;
using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Core.Paging;

namespace Movie.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public MoviesController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    // GET: api/Movie
    [HttpGet]
    public async Task<ActionResult<PagedResult<MovieDTO>>> GetMovies(int? pageSize, int? page)
    {
        PaginatedList<MovieDTO> movieDTOs = new PaginatedList<MovieDTO>((await _serviceManager.VideoMovieService.GetAllAsync()).Select(
            Movie => new MovieDTO()
            {
                Id = Movie.Id,
                Title = Movie.Title,
                Year = Movie.Year,
                Duration = Movie.Duration
            }).ToList(), pageSize ?? 10, page ?? 1);
        return Ok(new PagedResult<MovieDTO>(movieDTOs));
    }

    // GET: api/Movie/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDTO>> GetMovie(int id)
    {
        if (!(await _serviceManager.VideoMovieService.VideoMovieExists(id))) return NotFound();
        VideoMovie movie = await _serviceManager.VideoMovieService.GetAsync(id);

        MovieDTO movieDTO = new MovieDTO()
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration
        };

        return movieDTO;
    }

    // GET: api/Movie/5/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDTO>> GetMovieDetails(int id)
    {
        if (!(await _serviceManager.VideoMovieService.VideoMovieExists(id))) return NotFound();
        VideoMovie movie = await _serviceManager.VideoMovieService.GetAsync(id);
        movie.MovieDetails = await _serviceManager.MovieDetailsService.GetAsync(movie.Id);
        movie.Genre = (await _serviceManager.GenreService.GetAllAsync()).FirstOrDefault(e => e.Movies.Contains(movie));
        movie.Reviews = (await _serviceManager.ReviewService.GetAllAsync()).Where(e => e.MovieID == movie.Id).ToList();
        movie.Actors = (await _serviceManager.ActorService.GetMovieActors(movie.Id)).ToList();

        MovieDetailDTO movieDetails = new MovieDetailDTO()
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Synopsis = movie.MovieDetails.Synopsis,
            Language = movie.MovieDetails.Langueage,
            Budget = movie.MovieDetails.Budget,
            Reviews = movie.Reviews.Select(
                Review => new ReviewDTO()
                {
                    Id = Review.Id,
                    ReviewerName = Review.ReviewerName,
                    Comment = Review.Comment,
                    Rating = Review.Rating
                }).ToList() ?? null,
            Actors = movie.Actors.Select(
                Actor => new ActorDTO() { Id = Actor.Id, Name = Actor.Name, BirthYear = Actor.BirthYear }).ToList() ?? null,
            Genre = new GenreDTO() { Id = movie.Genre.Id, Name = movie.Genre.Name }
        };

        return movieDetails;
    }

    // PUT: api/Movie/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDTO moviedto)
    {
        if (id != moviedto.Id)
        {
            return BadRequest();
        }

        if (!(await _serviceManager.VideoMovieService.VideoMovieExists(id)))
        {
            return NotFound();
        }
        VideoMovie movie = (await _serviceManager.VideoMovieService.GetAsync(id));
        movie.MovieDetails = (await _serviceManager.MovieDetailsService.GetAsync(id));
        movie.Title = moviedto.Title ?? movie.Title;
        movie.Duration = moviedto.Duration ?? movie.Duration;
        movie.Year = moviedto.Year ?? movie.Year;
        movie.MovieDetails.Langueage = moviedto.Language ?? movie.MovieDetails.Langueage;
        movie.MovieDetails.Synopsis = moviedto.Synopsis ?? movie.MovieDetails.Synopsis;
        movie.MovieDetails.Budget = moviedto.Budget ?? movie.MovieDetails.Budget;

        if (moviedto.Genre != null)
        {
            List<Genre> genres = (await _serviceManager.GenreService.GetAllAsync()).ToList();
            if (genres.Select(e => e.Name == moviedto.Genre).Any())
            {
                movie.Genre = genres.Where(e => e.Name == moviedto.Genre).First();
            }
        }

        try
        {
            await _serviceManager.VideoMovieService.Update(movie);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!(await _serviceManager.VideoMovieService.VideoMovieExists(id)))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return Created();
    }

    // POST: api/Movie
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<MovieDTO>> PostMovie(MovieCreateDTO movieCreateDTO)
    {
        List<Genre> genres = (await _serviceManager.GenreService.GetAllAsync()).ToList();
        if (!genres.Where(e => e.Name == movieCreateDTO.Genre).Any()) return Problem(
            title: "Bad Input",
            detail: $"Genre {movieCreateDTO.Genre} existerar inte",
            type: "https://www.youtube.com/watch?v=dQw4w9WgXcQ&list=RDdQw4w9WgXcQ&start_radio=1",
            statusCode: StatusCodes.Status404NotFound);


        VideoMovie movie = new VideoMovie(movieCreateDTO.Title, movieCreateDTO.Year, movieCreateDTO.Duration);
        movie.Genre = genres.Where(e => e.Name == movieCreateDTO.Genre).First();
        movie.MovieDetails = new MovieDetails(movieCreateDTO.Synopsis, movieCreateDTO.Language, movieCreateDTO.Budget);
        await _serviceManager.VideoMovieService.Add(movie);

        return CreatedAtAction("GetMovie", new { id = movie.Id }, movieCreateDTO);
    }

    // DELETE: api/Movie/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        if (!(await _serviceManager.VideoMovieService.VideoMovieExists(id))) return NotFound();
        VideoMovie movie = await _serviceManager.VideoMovieService.GetAsync(id);
        await _serviceManager.VideoMovieService.Remove(movie);

        return NoContent();
    }
}
