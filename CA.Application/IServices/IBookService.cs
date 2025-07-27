using CA.Application.DTOs;

namespace CA.Application.IServices
{
    public interface IBookService
    {
        List<BookDTO> GetAllBooks();
        BookDTO GetBookById(Guid id);
        BookDTO AddBook(BookDTO book);
    }
}
