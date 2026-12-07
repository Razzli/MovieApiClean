using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;
using System.Linq.Expressions;

namespace Movie.Data.Repositiories
{
    public class ActorRepository : IActorRepository
    {
        private MovieApiContext _context;
        public ActorRepository(MovieApiContext context)
        {
            this._context = context;
        }

        public void Add(Actor actor)
        {
            _context.Actor.AddAsync(actor);
        }

        public async Task<bool> AnyAsync()
        {
            return await _context.Actor.AnyAsync();
        }

        public async Task<IEnumerable<Actor>> GetAllAsync()
        {
            return await _context.Actor.ToListAsync();
        }

        public async Task<Actor> GetAsync(int id)
        {
            return await _context.Actor.FindAsync(id);
        }

        public void Remove(Actor actor)
        {
            _context.Actor.Remove(actor);
        }

        public void Update(Actor actor)
        {
            _context.Actor.Update(actor);
        }
    }
}
