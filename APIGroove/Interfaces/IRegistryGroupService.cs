using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IRegistryGroupService
    {
        Task<string> RegisterUserToGroupClassAsync(RegisterGroupClassRequest request);
    }
}
