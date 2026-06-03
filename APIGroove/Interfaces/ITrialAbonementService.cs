namespace APIGroove.Interfaces
{
    public interface ITrialAbonementService
    {
        Task GrantTrialToNewClientAsync(int userId);
        Task<bool> HasUnusedTrialAsync(int userId);
    }
}
