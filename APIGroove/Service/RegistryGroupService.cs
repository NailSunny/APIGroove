using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;
using System;

namespace APIGroove.Service
{
    public class RegistryGroupService : IRegistryGroupService
    {
        private readonly ApplicationDbContext _context;

        public RegistryGroupService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> RegisterUserToGroupClassAsync(RegisterGroupClassRequest request)
        {
            // Получить занятие
            var groupClass = await _context.GroupClasses
                .FirstOrDefaultAsync(gc => gc.Id_group_class == request.GroupClassId);

            if (groupClass == null)
                return "Занятие не найдено.";

            var today = DateTime.Now.Date;

            // Получить действующий абонемент нужного типа
            var activeAbonement = await _context.ActiveAbonements
                .Include(aa => aa.Abonement)
                .Where(aa =>
                    aa.Id_user == request.UserId &&
                    aa.Abonement.Id_type == groupClass.Id_type &&
                    aa.Date_end >= today &&
                    aa.Ostatok > 0)
                .FirstOrDefaultAsync();

            if (activeAbonement == null)
                return "Нет подходящего абонемента: проверьте срок действия и остаток занятий.";

            // Проверить, записан ли уже пользователь
            bool alreadyRegistered = await _context.RegistryLists
                .AnyAsync(r => r.Id_user == request.UserId && r.Id_class == request.GroupClassId);

            if (alreadyRegistered)
                return "Вы уже записаны на это занятие.";

            // Добавление записи
            var registry = new RegistryList
            {
                Id_user = request.UserId,
                Id_class = request.GroupClassId,
                Id_active = activeAbonement.Id_active,
                Date_registry = DateTime.Now
            };

            activeAbonement.Ostatok -= 1;

            _context.RegistryLists.Add(registry);
            _context.ActiveAbonements.Update(activeAbonement);
            await _context.SaveChangesAsync();

            return "Вы успешно записаны на занятие.";
        }
    }
}
