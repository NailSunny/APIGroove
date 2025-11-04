using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IConfirmPurchaseService
    {
        Task<bool> ConfirmPurchaseAsync(ConfirmPurchaseDto dto);
    }
}
