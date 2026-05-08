using CountryStateAPI.Entity.Models;
using CountryStateAPI.Repository.Context;
using CountryStateAPI.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateAPI.Repository.Repositories
{
    public class StateRepository : IStateRepository
    {
        private readonly ApplicationDbContext _context;

        public StateRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<State>> GetAllAsync()
        {
            return await _context.States.Include(x => x.Country).ToListAsync();
        }

        public async Task AddAsync(State state)
        {
            await _context.States.AddAsync(state);

            await _context.SaveChangesAsync();
        }
    }
}
