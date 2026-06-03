using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class TrialAbonementService : ITrialAbonementService
    {
        private readonly ApplicationDbContext _context;

        public TrialAbonementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task GrantTrialToNewClientAsync(int userId)
        {
            var trialAbonement = await GetOrCreateTrialAbonementAsync();

            var alreadyGranted = await _context.ActiveAbonements
                .AnyAsync(a => a.Id_user == userId && a.Id_abonement == trialAbonement.Id_abonement);
            if (alreadyGranted)
                return;

            var purchase = new Purchase
            {
                Id_user = userId,
                Date_purchase = DateTime.Now,
                Summa = 0,
                Discount = 0,
                Status = MembershipStatus.Active
            };
            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            _context.Sostavs.Add(new Sostav
            {
                Id_purchase = purchase.Id_purchase,
                Id_abonement = trialAbonement.Id_abonement,
                Kol = 1
            });

            _context.ActiveAbonements.Add(new ActiveAbonement
            {
                Id_user = userId,
                Id_abonement = trialAbonement.Id_abonement,
                Id_purchase = purchase.Id_purchase,
                Ostatok = trialAbonement.Kol_classes,
                Date_activation = DateTime.Now,
                Date_end = TrialAbonementConstants.NoExpiryDate,
                Status = MembershipStatus.Active
            });

            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasUnusedTrialAsync(int userId)
        {
            var trialAbonement = await _context.Abonements
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.IsTrial);
            if (trialAbonement == null)
                return false;

            return await _context.ActiveAbonements
                .AnyAsync(a =>
                    a.Id_user == userId &&
                    a.Id_abonement == trialAbonement.Id_abonement &&
                    a.Status == MembershipStatus.Active &&
                    a.Ostatok > 0 &&
                    a.Date_end.Date >= DateTime.Now.Date);
        }

        private async Task<Abonement> GetOrCreateTrialAbonementAsync()
        {
            var trial = await _context.Abonements.FirstOrDefaultAsync(a => a.IsTrial);
            if (trial != null)
                return trial;

            trial = new Abonement
            {
                Name_abonement = TrialAbonementConstants.Name,
                Id_type = null,
                Is_private = false,
                Duration = "1 занятие",
                Price = 0,
                Kol_classes = 1,
                IsTrial = true
            };
            _context.Abonements.Add(trial);
            await _context.SaveChangesAsync();
            return trial;
        }
    }
}
