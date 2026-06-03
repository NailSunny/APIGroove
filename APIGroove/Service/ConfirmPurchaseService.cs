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

            var total = cartItems.Sum(x => x.Abonement.Price * x.Quantity);
            var discount = dto.Discount ?? 0;
            var finalPrice = total - discount;

            if (user.Balance < finalPrice) return false;

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                user.Balance -= finalPrice;

                var purchase = new Purchase
                {
                    Id_user = dto.UserId,
                    Date_purchase = DateTime.Now,
                    Discount = discount,
                    Summa = finalPrice,
                    Status = "Active"
                };
                _context.Users.Update(user);
                _context.Purchases.Add(purchase);
                await _context.SaveChangesAsync();

                foreach (var item in cartItems)
                {
                    var sostav = new Sostav
                    {
                        Id_purchase = purchase.Id_purchase,
                        Id_abonement = item.AbonementId,
                        Kol = item.Quantity
                    };
                    _context.Sostavs.Add(sostav);

                    var abonement = item.Abonement;
                    for (var i = 0; i < item.Quantity; i++)
                    {
                        var active = new ActiveAbonement
                        {
                            Id_user = dto.UserId,
                            Id_abonement = abonement.Id_abonement,
                            Id_purchase = purchase.Id_purchase,
                            Ostatok = abonement.Kol_classes,
                            Date_activation = DateTime.Now,
                            Date_end = DateTime.Now.AddMonths(1),
                            Status = MembershipStatus.Active
                        };
                        _context.ActiveAbonements.Add(active);
                    }
                }

                _context.CartItems.RemoveRange(cartItems);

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
