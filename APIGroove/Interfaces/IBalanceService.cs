namespace APIGroove.Interfaces
{
    public interface IBalanceService
    {
        Task<bool> TopUpBalanceAsync(int userId, int amount);
    }
}
