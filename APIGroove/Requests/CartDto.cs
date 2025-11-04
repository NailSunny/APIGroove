namespace APIGroove.Requests
{
    public class CartDto
    {
        public string Name { get; set; } = null!;
        public string Surname { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public List<CartItemDto> Items { get; set; } = new();
        public int Total { get; set; }
    }
}
