namespace APIGroove.Interfaces.SMS
{
    public interface IPasswordEmailResetService
    {
        Task<bool> RequestPasswordResetAsync(string email);
        Task<bool> VerifyAndResetPasswordAsync(string email, string code, string newPassword);
        Task<bool> VerifyResetCodeAsync(string email, string code);

    }
}
