using APIGroove.DataBaseContext;
using APIGroove.Helpers;
using APIGroove.Interfaces.SMS;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace APIGroove.Service.SMS_service
{
    public class PasswordResetService : IPasswordResetService
    {
        private readonly ISmsService _smsService;
        private readonly IDatabase _redis;
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public PasswordResetService(
            ISmsService smsService,
            IConnectionMultiplexer redis,
            ApplicationDbContext context,
            IPasswordHasher passwordHasher)
        {
            _smsService = smsService;
            _redis = redis.GetDatabase();
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<bool> RequestPasswordResetAsync(string phone)
        {
            var normalizedPhone = NormalizePhone(phone);
            var users = await _context.Users.ToListAsync();
            var user = users.FirstOrDefault(u => NormalizePhone(u.Phone) == normalizedPhone);

            if (user == null)
                return false;

            var code = new Random().Next(100000, 999999).ToString();
            await _redis.StringSetAsync($"pwd_reset:{normalizedPhone}", code, TimeSpan.FromMinutes(5));
            var message = $"Код для сброса пароля: {code}";

            // ⚠️ Отправка SMS не влияет на результат
            _ = _smsService.SendSmsAsync(normalizedPhone, message); // fire-and-forget (или лог)

            return true; // ✅ Пользователь найден и код сохранён

        }




        public async Task<bool> VerifyAndResetPasswordAsync(string phone, string code, string newPassword)
        {
            var normalizedPhone = NormalizePhone(phone);
            var savedCode = await _redis.StringGetAsync($"pwd_reset:{normalizedPhone}");
            if (savedCode != code)
                return false;

            var users = await _context.Users.ToListAsync();
            var user = users.FirstOrDefault(u => NormalizePhone(u.Phone) == normalizedPhone);

            if (user == null)
                return false;

            user.Password = _passwordHasher.Hash(newPassword);
            await _context.SaveChangesAsync();
            await _redis.KeyDeleteAsync($"pwd_reset:{normalizedPhone}");

            return true;
        }

        private string NormalizePhone(string phone)
        {
            var digits = new string(phone.Where(char.IsDigit).ToArray());

            if (digits.StartsWith("8")) digits = "7" + digits.Substring(1);
            if (!digits.StartsWith("7")) throw new ArgumentException("Некорректный номер");

            return $"+{digits}";
        }
        private string NormalizePhoneSafe(string phone)
        {
            try
            {
                return NormalizePhone(phone);
            }
            catch
            {
                return phone; // возвращаем исходное, если нормализация не удалась
            }
        }

        private string RemoveNonDigit(string input) => new string(input.Where(char.IsDigit).ToArray());


    }

}
