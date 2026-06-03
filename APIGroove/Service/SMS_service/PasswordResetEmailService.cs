using APIGroove.DataBaseContext;
using APIGroove.Helpers;
using APIGroove.Interfaces.SMS;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
namespace APIGroove.Service.SMS_service

{
    public class PasswordResetEmailService : IPasswordEmailResetService
    {
        private readonly IEmailService _emailService;
        private readonly IDatabase _redis;
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public PasswordResetEmailService(
            IEmailService emailService,
            IConnectionMultiplexer redis,
            ApplicationDbContext context,
            IPasswordHasher passwordHasher)
        {
            _emailService = emailService;
            _redis = redis.GetDatabase();
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<bool> RequestPasswordResetAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return false;

            var code = new Random().Next(100000, 999999).ToString();
            await _redis.StringSetAsync($"pwd_reset:{email}", code, TimeSpan.FromMinutes(10));

            var body = $"Ваш код для сброса пароля: {code}";
            return await _emailService.SendEmailAsync(email, "Сброс пароля", body);
        }

        public async Task<bool> VerifyAndResetPasswordAsync(string email, string code, string newPassword)
        {
            var savedCode = await _redis.StringGetAsync($"pwd_reset:{email}");
            if (savedCode != code)
                return false;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return false;

            user.Password = _passwordHasher.Hash(newPassword);
            await _context.SaveChangesAsync();
            await _redis.KeyDeleteAsync($"pwd_reset:{email}");

            return true;
        }
        public async Task<bool> VerifyResetCodeAsync(string email, string code)
        {
            var savedCode = await _redis.StringGetAsync($"pwd_reset:{email}");
            return savedCode == code;
        }
    }
}
