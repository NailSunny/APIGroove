using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class MembershipService : IMembershipService
    {
        private readonly ApplicationDbContext _context;

        public MembershipService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message)> FreezeAsync(int activeId, int userId)
        {
            var active = await _context.ActiveAbonements
                .FirstOrDefaultAsync(a => a.Id_active == activeId && a.Id_user == userId);

            if (active == null)
                return (false, "Абонемент не найден");

            if (active.Status == MembershipStatus.Frozen)
                return (false, "Абонемент уже заморожен");

            if (active.Status != MembershipStatus.Active)
                return (false, "Заморозка доступна только для активного абонемента");

            if (active.Ostatok <= 0)
                return (false, "Нельзя заморозить абонемент без оставшихся занятий");

            var now = DateTime.Now;
            if (active.Date_end.Date <= now.Date)
                return (false, "Нельзя заморозить истёкший абонемент");

            if (active.FreezeStartDate.HasValue)
                return (false, "Абонемент уже был заморожен ранее");

            var freezeStart = now;
            var daysLeft = (active.Date_end.Date - freezeStart.Date).Days;
            if (daysLeft < 0) daysLeft = 0;

            active.FreezeStartDate = freezeStart;
            active.Date_end = active.Date_end.AddDays(daysLeft);
            active.Status = MembershipStatus.Frozen;

            if (active.Id_purchase.HasValue)
            {
                var purchase = await _context.Purchases.FindAsync(active.Id_purchase.Value);
                if (purchase != null)
                {
                    purchase.FreezeStartDate = freezeStart;
                    purchase.Status = MembershipStatus.Frozen;
                }
            }

            await _context.SaveChangesAsync();
            return (true, "Абонемент заморожен");
        }

        public async Task<(bool Success, string Message)> UnfreezeAsync(int activeId, int userId)
        {
            var active = await _context.ActiveAbonements
                .FirstOrDefaultAsync(a => a.Id_active == activeId && a.Id_user == userId);

            if (active == null)
                return (false, "Абонемент не найден");

            if (active.Status != MembershipStatus.Frozen)
                return (false, "Абонемент не заморожен");

            if (!active.FreezeStartDate.HasValue)
                return (false, "Дата заморозки не указана");

            var daysLeft = (active.Date_end.Date - active.FreezeStartDate.Value.Date).Days;
            if (daysLeft < 0) daysLeft = 0;

            active.Date_end = active.Date_end.AddDays(daysLeft);
            active.FreezeStartDate = null;
            active.Status = MembershipStatus.Active;

            if (active.Id_purchase.HasValue)
            {
                var purchase = await _context.Purchases.FindAsync(active.Id_purchase.Value);
                if (purchase != null)
                {
                    purchase.FreezeStartDate = null;
                    purchase.Status = MembershipStatus.Active;
                }
            }

            await _context.SaveChangesAsync();
            return (true, "Абонемент разморожен");
        }
    }
}
