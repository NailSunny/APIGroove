using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterDto dto);
        Task<string?> LoginAsync(LoginDto dto);
        Task<bool> SendResetCodeAsync(string phoneNumber);
        Task<bool> ConfirmResetCodeAsync(string phoneNumber, string code);
        Task<bool> ResetPasswordAsync(string phoneNumber, string newPassword);
        Task<bool> EmailExistsAsync(string email);
    }
}
