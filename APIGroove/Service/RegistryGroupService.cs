using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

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
            var groupClass = await _context.GroupClasses
                .FirstOrDefaultAsync(gc => gc.Id_group_class == request.GroupClassId);

            if (groupClass == null)
                return "Занятие не найдено.";

            if (groupClass.Status != ScheduleStatus.Published)
                return "Запись на это занятие пока недоступна.";

            var today = DateTime.Now.Date;
            var classTypeId = groupClass.Id_type;

            var abonementsQuery = _context.ActiveAbonements
                .Include(aa => aa.Abonement)
                .Where(aa =>
                    aa.Id_user == request.UserId &&
                    aa.Status == MembershipStatus.Active &&
                    aa.Date_end.Date >= today &&
                    aa.Ostatok > 0 &&
                    (aa.Abonement!.Id_type == null || aa.Abonement.Id_type == classTypeId));

            if (request.UseTrial == true)
                abonementsQuery = abonementsQuery.Where(aa => aa.Abonement!.IsTrial);
            else
                abonementsQuery = abonementsQuery.Where(aa => !aa.Abonement!.IsTrial);

            var activeAbonement = await abonementsQuery
                .OrderBy(aa => aa.Date_activation)
                .ThenBy(aa => aa.Id_active)
                .FirstOrDefaultAsync();

            if (activeAbonement == null)
                return "Нет подходящего абонемента";

            var alreadyRegistered = await _context.RegistryLists
                .AnyAsync(r =>
                    r.Id_user == request.UserId &&
                    r.Id_class == request.GroupClassId &&
                    r.Status == RegistryListStatus.Active);

            if (alreadyRegistered)
                return "Вы уже записаны на это занятие.";

            var registeredCount = await _context.RegistryLists
                .CountAsync(r =>
                    r.Id_class == request.GroupClassId &&
                    r.Status == RegistryListStatus.Active);

            if (registeredCount >= groupClass.Max_capacity)
                return "На занятии нет свободных мест.";

            var registry = new RegistryList
            {
                Id_user = request.UserId,
                Id_class = request.GroupClassId,
                Id_active = activeAbonement.Id_active,
                Date_registry = DateTime.Now,
                Status = RegistryListStatus.Active
            };

            activeAbonement.Ostatok -= 1;
            if (activeAbonement.Ostatok <= 0)
            {
                activeAbonement.Ostatok = 0;
                activeAbonement.Date_end = today.AddDays(-1);
            }

            _context.RegistryLists.Add(registry);
            _context.ActiveAbonements.Update(activeAbonement);
            await _context.SaveChangesAsync();

            return "Вы успешно записаны на занятие.";
        }
    }
}
