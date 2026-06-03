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

        public PersonalTrainingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> RegisterPersonalTrainingAsync(RegisterPersClassRequest request)
        {
            var startTime = request.StartDateTime;

            var activeAbonement = await _context.ActiveAbonements
                .Include(a => a.Abonement)
                .Where(a =>
                    a.Id_user == request.UserId &&
                    a.Status == MembershipStatus.Active &&
                    a.Abonement.Is_private == true &&
                    !a.Abonement.IsTrial &&
                    a.Date_end >= DateTime.Now &&
                    a.Ostatok > 0)
                .FirstOrDefaultAsync();

            if (activeAbonement == null)
                return "Нет действующего персонального абонемента.";

            var openSlot = await _context.PersClasses
                .Where(p =>
                    p.Id_user_trainer == request.TrainerId &&
                    p.Date_pers_class.Date == startTime.Date &&
                    p.Date_pers_class.Hour == startTime.Hour &&
                    p.Date_pers_class.Minute == startTime.Minute &&
                    p.Status == ScheduleStatus.Published &&
                    p.Id_user == null)
                .FirstOrDefaultAsync();

            if (openSlot == null)
                return "Нет свободного опубликованного слота на это время.";

            var durationMinutes = openSlot.Duration > 0 ? openSlot.Duration : 60;
            var endTime = startTime.AddMinutes(durationMinutes);

            var groupOverlap = await _context.GroupClasses
                .Where(gc =>
                    gc.Id_hall == openSlot.Id_hall &&
                    gc.DateTime_start < endTime &&
                    gc.DateTime_start.AddMinutes(gc.Duration > 0 ? gc.Duration : durationMinutes) > startTime)
                .AnyAsync();

            if (groupOverlap)
                return "В выбранное время зал занят групповым занятием.";

            var hallBooked = await _context.PersClasses.AnyAsync(p =>
                p.Id_pers_class != openSlot.Id_pers_class &&
                p.Id_hall == openSlot.Id_hall &&
                p.Id_user != null &&
                p.Date_pers_class < endTime &&
                p.Date_pers_class.AddMinutes(p.Duration > 0 ? p.Duration : durationMinutes) > startTime);

            if (hallBooked)
                return "В это время зал уже занят другим персональным занятием.";

            openSlot.Id_user = request.UserId;
            if (activeAbonement.Abonement?.Id_type != null)
                openSlot.Id_type = activeAbonement.Abonement.Id_type.Value;
            activeAbonement.Ostatok -= 1;

            _context.ActiveAbonements.Update(activeAbonement);
            await _context.SaveChangesAsync();

            return "Запись на персональную тренировку выполнена.";
        }
    }
}
