using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface ICartService
    {
        Task<bool> AddToCartAsync(AddToCartDto dto);
        Task<bool> RemoveFromCartAsync(AddToCartDto dto);
        Task<CartDto?> GetCartAsync(int userId);
    }
}
