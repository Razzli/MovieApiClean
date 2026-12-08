using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Data.Data;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly MovieApiCleanContext _context;
    private readonly IUnitOfWork _unitOfWork;
    public ActorsController(MovieApiCleanContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }

    // GET: api/Actor
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActorDTO>>> GetActor()
    {
        var actorsDTO = (await _context.Actor.ToListAsync())
            .Select(Actor => new ActorDTO()
            {
                Id = Actor.Id,
                Name = Actor.Name,
                BirthYear = Actor.BirthYear,
            }).ToList();
        return actorsDTO;
    }

    // GET: api/Actor/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDTO>> GetActor(int id)
    {
        var actor = await _context.Actor.FindAsync(id);

        if (actor == null)
        {
            return NotFound();
        }

        ActorDTO actorDTO = new ActorDTO { Id = actor.Id, Name = actor.Name , BirthYear = actor.BirthYear};

        return actorDTO;
    }

    // PUT: api/Actor/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int? id, ActorUpdateDTO actorDTO)
    {
        if (id != actorDTO.Id)
        {
            return BadRequest();
        }

        if (!ActorExists(id))
        {
            return NotFound();
        }
        Actor actor = await _context.Actor.FindAsync(id);

        actor.Name = actorDTO.Name ?? actor.Name;
        actor.BirthYear = actorDTO.BirthYear ?? actor.BirthYear;

        _context.Entry(actor).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ActorExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Actor
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<ActorDTO>> PostActor(ActorCreateDTO actorDTO)
    {
        var actor = new Actor(actorDTO.Name, actorDTO.BirthYear);
        _context.Actor.Add(actor);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetActor", new { id = actor.Id }, actorDTO);
    }

    // POST: api/movies/3/Actor/2
    [HttpPost("/api/movies/{movieID}/actors/{actorID}")]
    public async Task<ActionResult> PostMovieActor(int? movieID, int? actorID)
    {
        if (!ActorExists(actorID))
        {
            return NotFound();
        }

        if (!_context.Movie.Any(e => e.Id == movieID))
        {
            return NotFound();
        }
        var movie = await _context.Movie.FindAsync(movieID);
        var actor = await _context.Actor.FindAsync(actorID);
        if (movie.Actors.Contains(actor)){
            return BadRequest();
        }

        movie.Actors.Add(actor);
        await _context.SaveChangesAsync();

        return Accepted();
    }

    // DELETE: api/Actor/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int? id)
    {
        var actor = await _context.Actor.FindAsync(id);
        if (actor == null)
        {
            return NotFound();
        }

        _context.Actor.Remove(actor);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ActorExists(int? id)
    {
        return _context.Actor.Any(e => e.Id == id);
    }
}
