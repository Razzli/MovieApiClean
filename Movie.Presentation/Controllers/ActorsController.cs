using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Contracts.Contracts.Services;
using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Core.Paging;

namespace Movie.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public ActorsController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    // GET: api/Actor
    [HttpGet]
    [Produces("application/json")]
    public async Task<ActionResult<PagedResult<ActorDTO>>> GetActor(int? pageSize, int? page)
    {
        PaginatedList<ActorDTO> actorsDTO = new PaginatedList<ActorDTO>((await _serviceManager.ActorService.GetAllAsync())
            .Select(Actor => new ActorDTO()
            {
                Id = Actor.Id,
                Name = Actor.Name,
                BirthYear = Actor.BirthYear,
            }).ToList(), pageSize ?? 10, page ?? 1);
        

        return new PagedResult<ActorDTO>(actorsDTO);
    }

    // GET: api/Actor/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDTO>> GetActor(int id)
    {
        var actor = await _serviceManager.ActorService.GetAsync(id);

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
    public async Task<IActionResult> PutActor(int id, ActorUpdateDTO actorDTO)
    {
        if (id != actorDTO.Id)
        {
            return BadRequest();
        }

        if (!(await _serviceManager.ActorService.ActorExists(id)))
        {
            return NotFound();
        }
        Actor actor = await _serviceManager.ActorService.GetAsync(id);

        actor.Name = actorDTO.Name ?? actor.Name;
        actor.BirthYear = actorDTO.BirthYear ?? actor.BirthYear;

        try
        {
            await _serviceManager.ActorService.Update(actor);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!(await _serviceManager.ActorService.ActorExists(id)))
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
        await _serviceManager.ActorService.Add(actor);

        return CreatedAtAction("GetActor", new { id = actor.Id }, actorDTO);
    }
    //Todo: create service for this
    // POST: api/movies/3/Actor/2
    [HttpPost("/api/movies/{movieID}/actors/{actorID}")]
    public async Task<ActionResult> PostMovieActor(int movieID, int actorID)
    {
        if (!(await _serviceManager.ActorService.ActorExists(actorID)))
        {
            return NotFound();
        }

        if (!(await _serviceManager.VideoMovieService.VideoMovieExists(movieID)))
        {
            return NotFound();
        }
        var movie = await _serviceManager.VideoMovieService.GetAsync(movieID);
        var actor = await _serviceManager.ActorService.GetAsync(actorID);
        if (movie.Actors.Contains(actor)){
            return BadRequest();
        }

        await _serviceManager.VideoMovieService.AddActor(movie, actor);

        return Accepted();
    }

    // DELETE: api/Actor/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int id)
    {
        Actor actor = await _serviceManager.ActorService.GetAsync(id);
        if (actor == null)
        {
            return NotFound();
        }

        await _serviceManager.ActorService.Remove(actor);

        return NoContent();
    }
}
