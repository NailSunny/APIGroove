using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace APIGroove.Service
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private static readonly Dictionary<string, string> _resetCodes = new();
        private readonly IConfiguration _config;
        public AuthService(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            if (_context.Users.Any(u => u.Email == dto.Email))
                return false;

            var user = new User
            {
                Name_user = dto.Name_user,
                Familia_user = dto.Familia_user,
                Email = dto.Email,
                Phone = dto.Phone,
                Password = dto.Password,
                Balance = 0,
                Role = dto.Role ?? "Client"
            };

            // 👇 если тренер
            if (user.Role == "Trainer")
            {
                var trainer = new Trainer
                {
                    Name_trainer = dto.Name_user,
                    Familia_trainer = dto.Familia_user
                };

                _context.Trainers.Add(trainer);
                await _context.SaveChangesAsync();

                user.TrainerId = trainer.Id_trainer;
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<string?> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || dto.Password != user.Password) return null;

            return GenerateJwtToken(user);
        }

        public async Task<bool> SendResetCodeAsync(string phoneNumber)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Phone == phoneNumber);
            if (user == null) return false;

            var code = new Random().Next(100000, 999999).ToString();
            _resetCodes[phoneNumber] = code;

            Console.WriteLine($"Code sent to {phoneNumber}: {code}");

            return true;
        }

        public Task<bool> ConfirmResetCodeAsync(string phoneNumber, string code)
        {
            Console.WriteLine("Текущее содержимое _resetCodes:");
            foreach (var entry in _resetCodes)
            {
                Console.WriteLine($"📱 {entry.Key} => {entry.Value}");
            }
            if (_resetCodes.TryGetValue(phoneNumber, out var storedCode))
            {
                if (storedCode == code)
                {
                    Console.WriteLine($"Код подтверждён для номера {phoneNumber}");
                    return Task.FromResult(true);
                }
                else
                {
                    Console.WriteLine($"Неверный код для номера {phoneNumber}. Ожидался: {storedCode}, введён: {code}");
                    return Task.FromResult(false);
                }
            }
            else
            {
                Console.WriteLine($"Код для номера {phoneNumber} не найден");
                return Task.FromResult(false);
            }
        }

        public async Task<bool> ResetPasswordAsync(string phoneNumber, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Phone == phoneNumber);
            if (user == null) return false;

            user.Password = newPassword;
            await _context.SaveChangesAsync();

            _resetCodes.Remove(phoneNumber);
            return true;
        }
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id_user.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(3),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

}
