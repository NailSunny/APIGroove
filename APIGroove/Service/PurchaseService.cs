using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class PurchaseService : IPurchaseService
    {
        private readonly ApplicationDbContext _context;

        public PurchaseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PurchaseDto>> GetUserPurchasesAsync(int userId)
        {
            var purchases = await _context.Purchases
                .Where(p => p.Id_user == userId)
                .Include(p => p.Sostav)
                    .ThenInclude(s => s.Abonement)
                .ToListAsync();

            var result = new List<PurchaseDto>();
            foreach (var p in purchases)
            {
                var items = p.Sostav.Select(s => new PurchaseItemDto
                {
                    AbonementName = s.Abonement?.Name_abonement ?? "",
                    Quantity = s.Kol,
                    UnitPrice = s.Abonement?.Price ?? 0
                }).ToList();

                var totalBefore = items.Sum(i => i.Total);
                var discount = p.Discount ?? 0;
                var totalAfter = totalBefore - (totalBefore * discount / 100);
                var canCancel = p.Status == "Active" && await CanCancelPurchaseAsync(p, userId);

                result.Add(new PurchaseDto
                {
                    Id_purchase = p.Id_purchase,
                    Date_purchase = p.Date_purchase,
                    Discount = discount,
                    Items = items,
                    TotalBeforeDiscount = totalBefore,
                    TotalAfterDiscount = totalAfter,
                    Status = p.Status ?? "Active",
                    CanCancel = canCancel
                });
            }

            return result;
        }

        private static bool IsTrialPurchase(Purchase purchase) =>
            purchase.Sostav.Any(s => s.Abonement?.IsTrial == true);

        private async Task<bool> CanCancelPurchaseAsync(Purchase purchase, int userId)
        {
            if (purchase.Status != MembershipStatus.Active) return false;
            if (IsTrialPurchase(purchase)) return false;

            var abonementIds = purchase.Sostav.Select(s => s.Id_abonement).ToList();
            var actives = await _context.ActiveAbonements
                .Include(a => a.Abonement)
                .Where(a => a.Id_user == userId && abonementIds.Contains(a.Id_abonement))
                .ToListAsync();

            var toRemove = new List<ActiveAbonement>();
            foreach (var s in purchase.Sostav)
            {
                var unused = actives
                    .Where(a =>
                        a.Id_abonement == s.Id_abonement &&
                        a.Ostatok >= (a.Abonement?.Kol_classes ?? 0) &&
                        !toRemove.Contains(a))
                    .ToList();

                foreach (var active in unused)
                {
                    if (await _context.RegistryLists.AnyAsync(r =>
                            r.Id_active == active.Id_active && r.Status == RegistryListStatus.Active))
                        return false;
                }

                if (unused.Count < s.Kol) return false;
                toRemove.AddRange(unused.Take(s.Kol));
            }

            return toRemove.Count > 0;
        }

        public async Task<List<PurchaseAdminDto>> GetAllAdminAsync(DateTime? from = null, DateTime? to = null, string? search = null)
        {
            var query = _context.Purchases
                .Include(p => p.User)
                .Include(p => p.Sostav)
                    .ThenInclude(s => s.Abonement)
                .AsQueryable();

            if (from.HasValue)
                query = query.Where(p => p.Date_purchase.Date >= from.Value.Date);
            if (to.HasValue)
                query = query.Where(p => p.Date_purchase.Date <= to.Value.Date);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(p =>
                    (p.User!.Familia_user != null && p.User.Familia_user.ToLower().Contains(term)) ||
                    (p.User.Name_user != null && p.User.Name_user.ToLower().Contains(term)) ||
                    (p.User.Patronymic != null && p.User.Patronymic.ToLower().Contains(term)));
            }

            var purchases = await query
                .OrderByDescending(p => p.Date_purchase)
                .ToListAsync();

            var result = new List<PurchaseAdminDto>();
            foreach (var p in purchases)
            {
                var clientName = BuildFullName(p.User?.Familia_user, p.User?.Name_user, p.User?.Patronymic);
                var abonements = string.Join(", ",
                    p.Sostav.Select(s => $"{s.Abonement?.Name_abonement} x{s.Kol}"));
                var canCancel = p.Status == MembershipStatus.Active
                    && await CanCancelPurchaseAsync(p, p.Id_user);

                result.Add(new PurchaseAdminDto
                {
                    Id_purchase = p.Id_purchase,
                    Id_user = p.Id_user,
                    ClientFullName = clientName,
                    AbonementSummary = abonements,
                    Date_purchase = p.Date_purchase,
                    Summa = p.Summa,
                    Discount = p.Discount,
                    Status = p.Status,
                    CanCancel = canCancel
                });
            }

            return result;
        }

        public async Task<bool> CancelPurchaseAsync(int purchaseId)
        {
            var purchase = await _context.Purchases
                .Include(p => p.User)
                .Include(p => p.Sostav)
                    .ThenInclude(s => s.Abonement)
                .FirstOrDefaultAsync(p => p.Id_purchase == purchaseId);

            if (purchase == null || purchase.Status != MembershipStatus.Active)
                return false;

            if (!await CanCancelPurchaseAsync(purchase, purchase.Id_user))
                return false;

            var abonementIds = purchase.Sostav.Select(s => s.Id_abonement).ToList();
            var actives = await _context.ActiveAbonements
                .Include(a => a.Abonement)
                .Where(a => a.Id_user == purchase.Id_user && abonementIds.Contains(a.Id_abonement))
                .ToListAsync();

            var toRemove = new List<ActiveAbonement>();
            foreach (var s in purchase.Sostav)
            {
                var unused = actives
                    .Where(a =>
                        a.Id_abonement == s.Id_abonement &&
                        a.Ostatok >= (a.Abonement?.Kol_classes ?? 0) &&
                        !toRemove.Contains(a))
                    .Take(s.Kol)
                    .ToList();
                toRemove.AddRange(unused);
            }

            _context.ActiveAbonements.RemoveRange(toRemove);

            if (purchase.User != null)
                purchase.User.Balance += purchase.Summa;

            purchase.Status = MembershipStatus.Cancelled;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(bool Success, string Message)> CancelPurchaseByUserAsync(int purchaseId, int userId)
        {
            var purchase = await _context.Purchases
                .Include(p => p.User)
                .Include(p => p.Sostav)
                    .ThenInclude(s => s.Abonement)
                .FirstOrDefaultAsync(p => p.Id_purchase == purchaseId && p.Id_user == userId);

            if (purchase == null)
                return (false, "Покупка не найдена");

            if (purchase.Status != "Active")
                return (false, "Покупка уже отменена");

            if (!await CanCancelPurchaseAsync(purchase, userId))
                return (false, "Отмена невозможна: абонемент уже использован или есть записи на занятия");

            var abonementIds = purchase.Sostav.Select(s => s.Id_abonement).ToList();
            var actives = await _context.ActiveAbonements
                .Include(a => a.Abonement)
                .Where(a => a.Id_user == userId && abonementIds.Contains(a.Id_abonement))
                .ToListAsync();

            var toRemove = new List<ActiveAbonement>();
            foreach (var s in purchase.Sostav)
            {
                var unused = actives
                    .Where(a =>
                        a.Id_abonement == s.Id_abonement &&
                        a.Ostatok >= (a.Abonement?.Kol_classes ?? 0) &&
                        !toRemove.Contains(a))
                    .Take(s.Kol)
                    .ToList();
                toRemove.AddRange(unused);
            }

            _context.ActiveAbonements.RemoveRange(toRemove);

            if (purchase.User != null)
                purchase.User.Balance += purchase.Summa;

            purchase.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return (true, "Покупка отменена, средства возвращены на баланс");
        }

        private static string BuildFullName(string? familia, string? name, string? patronymic)
        {
            return string.Join(" ", new[] { familia, name, patronymic }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }
    }
}
