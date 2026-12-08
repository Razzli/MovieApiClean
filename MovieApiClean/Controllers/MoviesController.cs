using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Data.Data;
using System.Reflection;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly MovieApiCleanContext _context;
    private readonly IUnitOfWork _unitOfWork;
    public MoviesController(MovieApiCleanContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }

    // GET: api/Movie
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDTO>>> GetMovies()
    {
        var movieDTOs = (await _context.Movie.ToListAsync()).Select(
            Movie => new MovieDTO() 
            { 
                Id = Movie.Id,
                Title = Movie.Title,
                Year = Movie.Year,
                Duration = Movie.Duration
            }).ToList();
        return movieDTOs;
    }

    // GET: api/Movie/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDTO>> GetMovie(int id)
    {
        var movie = await _context.Movie.FindAsync(id);

        if (movie == null)
        {
            return NotFound();
        }
        var movieDTO = new MovieDTO()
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
        var movie = await _context.Movie.FindAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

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
                Review => new ReviewDTO() { Id = Review.Id, ReviewerName = Review.ReviewerName, 
                    Comment = Review.Comment, Rating = Review.Rating}).ToList(),
            Actors = movie.Actors.Select(
                Actor => new ActorDTO() { Id = Actor.Id, Name = Actor.Name, BirthYear = Actor.BirthYear}).ToList(),
            Genre = new GenreDTO() { Id = movie.Genre.Id, Name = movie.Genre.Name }
        };

        return movieDetails;
    }

    // PUT: api/Movie/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int? id, MovieUpdateDTO moviedto)
    {
        if (id != moviedto.Id)
        {
            return BadRequest();
        }

        if (!MovieExists(id))
        {
            return NotFound();
        }
        VideoMovie movie = (await _context.Movie.FindAsync(id));
        movie.Title = moviedto.Title ?? movie.Title;
        movie.Duration = moviedto.Duration ?? movie.Duration;
        movie.Year = moviedto.Year ?? movie.Year;
        movie.MovieDetails.Langueage = moviedto.Language ?? movie.MovieDetails.Langueage;
        movie.MovieDetails.Synopsis = moviedto.Synopsis ?? movie.MovieDetails.Synopsis;
        movie.MovieDetails.Budget = moviedto.Budget ?? movie.MovieDetails.Budget;

        _context.Entry(movie).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!MovieExists(id))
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
        var movie = new VideoMovie(movieCreateDTO.Title, movieCreateDTO.Year, movieCreateDTO.Duration);
        movie.MovieDetails = new MovieDetails(movieCreateDTO.Synopsis, movieCreateDTO.Language, movieCreateDTO.Budget);
        _context.Movie.Add(movie);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetMovie", new { id = movie.Id }, movieCreateDTO);
    }
    
    // DELETE: api/Movie/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int? id)
    {
        var movie = await _context.Movie.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _context.Movie.Remove(movie);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool MovieExists(int? id)
    {
        return _context.Movie.Any(e => e.Id == id);
    }
}
