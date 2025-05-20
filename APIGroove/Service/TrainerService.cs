using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class TrainerService : ITrainerService
    {
        private readonly ApplicationDbContext _context;

        public TrainerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TrainerDto>> GetAllTrainersAsync()
        {
            return await _context.Trainers
                .Select(t => new TrainerDto
                {
                    Id_trainer = t.Id_trainer,
                    Name_trainer = t.Name_trainer,
                    Familia_trainer = t.Familia_trainer,
                    Photo = t.Photo,
                    Information = t.Information
                })
                .ToListAsync();
        }

        public async Task<TrainerDto?> GetTrainerByIdAsync(int id)
        {
            return await _context.Trainers
                .Where(t => t.Id_trainer == id)
                .Select(t => new TrainerDto
                {
                    Id_trainer = t.Id_trainer,
                    Name_trainer = t.Name_trainer,
                    Familia_trainer = t.Familia_trainer,
                    Photo = t.Photo,
                    Information = t.Information
                })
                .FirstOrDefaultAsync();
        }
    }
}
