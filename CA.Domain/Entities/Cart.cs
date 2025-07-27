namespace CA.Domain.Entities
{
    public class Cart
    {
        public Guid Id { get; set; }

        public int Quantity { get; set; }

        public User User { get; set; }
        public Guid userId { get; set; }

        public Book Book { get; set; }
        public Guid bookId { get; set; }
    }
}
