namespace CA.Domain.Entities
{

    public class Book
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public DateTime Created { get; set; }
        public bool IsDeleted { get; set; }
    }
}
