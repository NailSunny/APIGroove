using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class BalanceService : IBalanceService
    {
        private readonly ApplicationDbContext _context;

        public BalanceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> TopUpBalanceAsync(int userId, int amount)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id_user == userId);
            if (user == null) return false;

            user.Balance += amount;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
