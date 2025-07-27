using AutoMapper;
using CA.Application.DTOs;
using CA.Domain.Entities;
using CA.Application.IServices;
using CA.Domain.IRepository;

namespace CA.Application.Services
{
    public class BookService : IBookService
    { 
        private readonly IMapper _mapper;
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository, IMapper mapper) {
            _bookRepository = bookRepository;
            _mapper = mapper;
        }

        public List<BookDTO> GetAllBooks()
        {
            var book = _bookRepository.GetAllBooks();
            return _mapper.Map<List<BookDTO>>(book);
        }
        public BookDTO GetBookById(Guid id)
        {
            var book = _bookRepository.GetBookById(id);
            return _mapper.Map<BookDTO>(book);

        }
        public BookDTO AddBook(BookDTO book)
        {
            if (book == null) throw new ArgumentNullException("The input ins null");

            var boo = new Book
            {
                Id = Guid.NewGuid(),
                Name = book.Name,
                Description = book.Description,
                Price = book.Price,
                Created = DateTime.Now,
                IsDeleted = false
            };
            _bookRepository.AddBook(boo);

            return _mapper.Map<BookDTO>(boo);

        }
    }
}
