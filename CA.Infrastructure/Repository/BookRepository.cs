using Microsoft.EntityFrameworkCore;
using CA.Domain.Entities;
using CA.Infrastructure.Data;
using CA.Domain.IRepository;

namespace CA.Infrastructure.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly DBcontext _context ;   
        public BookRepository(DBcontext context) {
            _context = context;
        }
        public IEnumerable<Book> GetAllBooks()
        {
            var book = _context.Books.ToList();
            return book;
        }

        public Book GetBookById(Guid id)
        {
            var book = _context.Books.FirstOrDefault(x => x.Id == id);
            return book;
        }

        public Book AddBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
            return book;
        }
    }
}
