using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class UserAbonementService : IUserAbonementService
    {
        private readonly ApplicationDbContext _context;

        public UserAbonementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserAbonementDto>> GetUserAbonementsAsync(int userId)
        {
            var activeAbonements = await _context.ActiveAbonements
                .Include(a => a.Abonement)
                .Where(a => a.Id_user == userId)
                .OrderByDescending(a => a.Date_activation)
                .ToListAsync();

            var now = DateTime.Now;

            return activeAbonements.Select(active =>
            {
                var isTrial = active.Abonement?.IsTrial == true;
                var status = GetDisplayStatus(active, now);
                var canFreeze = active.Status == MembershipStatus.Active
                    && active.Ostatok > 0
                    && active.Date_end.Date > now.Date
                    && !active.FreezeStartDate.HasValue
                    && !isTrial;
                var canUnfreeze = active.Status == MembershipStatus.Frozen;

                return new UserAbonementDto
                {
                    IdActive = active.Id_active,
                    IdPurchase = active.Id_purchase ?? 0,
                    AbonementName = active.Abonement?.Name_abonement ?? "",
                    TotalClasses = active.Abonement?.Kol_classes ?? 0,
                    Ostatok = active.Ostatok,
                    DateActivation = active.Date_activation,
                    DateEnd = active.Date_end,
                    Status = status,
                    IsTrial = isTrial,
                    CanFreeze = canFreeze,
                    CanUnfreeze = canUnfreeze
                };
            }).ToList();
        }

        private static string GetDisplayStatus(ActiveAbonement active, DateTime now)
        {
            if (active.Status == MembershipStatus.Frozen)
                return "Заморожен";
            if (active.Ostatok <= 0)
                return "Закрыт";
            if (active.Date_end.Date < now.Date)
                return "Истёк";
            return "Активен";
        }
    }
}
