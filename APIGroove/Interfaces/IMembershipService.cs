namespace APIGroove.Interfaces
{
    public interface IMembershipService
    {
        Task<(bool Success, string Message)> FreezeAsync(int activeId, int userId);
        Task<(bool Success, string Message)> UnfreezeAsync(int activeId, int userId);
    }
}
