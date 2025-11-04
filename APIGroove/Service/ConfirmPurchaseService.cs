using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;
using System;

namespace APIGroove.Service
{
    public class ConfirmPurchaseService : IConfirmPurchaseService
    {
        private readonly ApplicationDbContext _context;

        public ConfirmPurchaseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ConfirmPurchaseAsync(ConfirmPurchaseDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null) return false;

            var cartItems = await _context.CartItems
                .Include(c => c.Abonement)
                .Where(c => c.UserId == dto.UserId)
                .ToListAsync();

            if (!cartItems.Any()) return false;

            var total = cartItems.Sum(x => x.Abonement.Price);
            var discount = dto.Discount ?? 0;
            var finalPrice = total - discount;

            if (user.Balance < finalPrice) return false;

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Списываем баланс
                user.Balance -= finalPrice;

                // 2. Добавляем покупку
                var purchase = new Purchase
                {
                    Id_user = dto.UserId,
                    Date_purchase = DateTime.Now,
                    Discount = discount,
                    Summa = finalPrice
                };
                _context.Users.Update(user);
                _context.Purchases.Add(purchase);
                await _context.SaveChangesAsync();

                // 3. Добавляем состав покупки и активируем абонементы
                foreach (var item in cartItems)
                {
                    // Состав
                    var sostav = new Sostav
                    {
                        Id_purchase = purchase.Id_purchase,
                        Id_abonement = item.AbonementId,
                        Kol = 1 // или больше, если поддерживается
                    };
                    _context.Sostavs.Add(sostav);

                    // Активный абонемент
                    var abonement = item.Abonement;
                    var active = new ActiveAbonement
                    {
                        Id_user = dto.UserId,
                        Id_abonement = abonement.Id_abonement,
                        Ostatok = abonement.Kol_classes,
                        Date_activation = DateTime.Now,
                        Date_end = DateTime.Now.AddMonths(1)
                    };
                    _context.ActiveAbonements.Add(active);
                }

                // 4. Очищаем корзину
                _context.CartItems.RemoveRange(cartItems);

                // 5. Сохраняем изменения
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }
    }
}
