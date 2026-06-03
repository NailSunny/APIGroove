using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IPurchaseService
    {
        Task<List<PurchaseDto>> GetUserPurchasesAsync(int userId);
        Task<List<PurchaseAdminDto>> GetAllAdminAsync(DateTime? from = null, DateTime? to = null, string? search = null);
        Task<bool> CancelPurchaseAsync(int purchaseId);
        Task<(bool Success, string Message)> CancelPurchaseByUserAsync(int purchaseId, int userId);
    }
}
