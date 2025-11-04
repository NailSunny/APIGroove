using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;
using System;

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
                .ToListAsync();

            // Берем Id абонементов у пользователя
            var abonementIds = activeAbonements.Select(a => a.Id_abonement).Distinct().ToList();

            // Загружаем составы всех покупок, в которых эти абонементы участвовали
            var sostavs = await _context.Sostavs
                .Where(s => abonementIds.Contains(s.Id_abonement))
                .ToListAsync();

            // Загружаем все покупки пользователя
            var userPurchases = await _context.Purchases
                .Where(p => p.Id_user == userId)
                .Select(p => p.Id_purchase)
                .ToListAsync();

            var result = activeAbonements.Select(active =>
            {
                // Найти состав, который содержит нужный абонемент и принадлежит пользователю
                var matchingSostav = sostavs
                    .FirstOrDefault(s => s.Id_abonement == active.Id_abonement && userPurchases.Contains(s.Id_purchase));

                return new UserAbonementDto
                {
                    IdPurchase = matchingSostav?.Id_purchase ?? 0,
                    AbonementName = active.Abonement.Name_abonement,
                    TotalClasses = active.Abonement.Kol_classes,
                    Ostatok = active.Ostatok,
                    DateActivation = active.Date_activation,
                    DateEnd = active.Date_activation.AddMonths(1),
                    Status = GetStatus(active.Date_activation, active.Date_end, active.Ostatok)
                };
            }).ToList();

            return result;
        }

        private string GetStatus(DateTime dateStart, DateTime dateEnd, int ostatok)
        {
            if (ostatok <= 0) return "Закрыт";
            if (DateTime.Now > dateEnd) return "Просрочен";
            return "Активен";
        }
    }

}
