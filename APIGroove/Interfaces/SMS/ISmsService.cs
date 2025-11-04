namespace APIGroove.Interfaces.SMS
{
    public interface ISmsService
    {
        Task<bool> SendSmsAsync(string phoneNumber, string message);
    }

}
