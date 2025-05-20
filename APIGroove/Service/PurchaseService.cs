using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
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

            var result = purchases.Select(p => {
                var items = p.Sostav.Select(s => new PurchaseItemDto
                {
                    AbonementName = s.Abonement.Name_abonement,
                    Quantity = s.Kol,
                    UnitPrice = s.Abonement.Price
                }).ToList();

                var totalBefore = items.Sum(i => i.Total);
                var discount = p.Discount ?? 0;
                var totalAfter = totalBefore - (totalBefore * discount / 100);

                return new PurchaseDto
                {
                    Id_purchase = p.Id_purchase,
                    Date_purchase = p.Date_purchase,
                    Discount = discount,
                    Items = items,
                    TotalBeforeDiscount = totalBefore,
                    TotalAfterDiscount = totalAfter
                };
            }).ToList();

            return result;
        }
    }

}
