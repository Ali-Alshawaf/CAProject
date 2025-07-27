namespace CA.Application.DTOs
{
    public class CartDTO
    {
        public int Quantity { get; set; }
        public Guid BookId { get; set; }
        public BookDTO Book { get; set; }
    }
}
