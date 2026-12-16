using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;
using Movie.Data.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Data.Repositiories
{
    public class ActorVideoMovieRepository : IActorVideoMovieRepository
    {
        private readonly MovieApiCleanContext _context;
        public ActorVideoMovieRepository(MovieApiCleanContext context)
        {
            this._context = context;
        }

        public async Task<bool> AnyAsync()
        {
            return await _context.ActorVideoMovie.AnyAsync();
        }

        public async Task<IEnumerable<ActorVideoMovie>> GetAllAsync()
        {
            return await _context.ActorVideoMovie.ToListAsync();
        }
    }
}
