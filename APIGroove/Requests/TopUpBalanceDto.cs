using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests
{
    public class TopUpBalanceDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Сумма пополнения должна быть положительной")]
        public int Amount { get; set; }
    }
}
