using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;
using System;

namespace APIGroove.Service
{
    public class AbonementService : IAbonementService
    {
        private readonly ApplicationDbContext _context;

        public AbonementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AbonementDto>> GetAllAbonementsAsync()
        {
            return await _context.Abonements
                .Select(a => new AbonementDto
                {
                    Name = a.Name_abonement,
                    Price = a.Price
                })
                .ToListAsync();
        }
    }
}
