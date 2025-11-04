namespace APIGroove.Interfaces.SMS
{
    public interface IPasswordResetService
    {
        Task<bool> RequestPasswordResetAsync(string phone);
        Task<bool> VerifyAndResetPasswordAsync(string phone, string code, string newPassword);
    }

}
