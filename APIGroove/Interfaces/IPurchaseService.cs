using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IPurchaseService
    {
        Task<List<PurchaseDto>> GetUserPurchasesAsync(int userId);
    }
}
