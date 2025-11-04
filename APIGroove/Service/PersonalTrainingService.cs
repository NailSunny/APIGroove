using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;
using System;

namespace APIGroove.Service
{
    public class PersonalTrainingService : IPersonalTrainingService
    {
        private readonly ApplicationDbContext _context;

        private const int FixedHallId = 1; // фиксированный зал

        public PersonalTrainingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> RegisterPersonalTrainingAsync(RegisterPersClassRequest request)
        {
            var startTime = request.StartDateTime;
            var endTime = startTime.AddMinutes(60);

            // Проверка занятости зала
            var overlap = await _context.GroupClasses
                .Where(gc => gc.Id_hall == FixedHallId &&
                             gc.DateTime_start < endTime &&
                             gc.DateTime_start.AddMinutes(gc.Duration) > startTime)
                .AnyAsync();

            if (overlap)
                return "В выбранное время зал занят групповым занятием.";

            // Поиск подходящего персонального абонемента
            var activeAbonement = await _context.ActiveAbonements
                .Include(a => a.Abonement)
                .Where(a =>
                    a.Id_user == request.UserId &&
                    a.Abonement.Is_private == true &&
                    a.Date_end >= DateTime.Now &&
                    a.Ostatok > 0)
                .FirstOrDefaultAsync();

            if (activeAbonement == null)
                return "Нет действующего персонального абонемента.";

            // Создание записи о персональной тренировке
            var persClass = new PersClass
            {
                Id_user = request.UserId,
                Id_trainer = request.TrainerId,
                Id_type = activeAbonement.Abonement.Id_type,
                Date_pers_class = startTime,
                Id_hall = FixedHallId
            };

            activeAbonement.Ostatok -= 1;

            _context.PersClasses.Add(persClass);
            _context.ActiveAbonements.Update(activeAbonement);
            await _context.SaveChangesAsync();

            return "Запись на персональную тренировку выполнена.";
        }
    }
}
