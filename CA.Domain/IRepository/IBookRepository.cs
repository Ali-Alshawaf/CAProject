using CA.Domain.Entities;

namespace CA.Domain.IRepository
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAllBooks();
        Book GetBookById(Guid id);
        Book AddBook(Book book);
    }
}
