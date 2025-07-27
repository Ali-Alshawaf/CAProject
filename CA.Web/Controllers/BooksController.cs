using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CA.Domain.Entities;

using Microsoft.EntityFrameworkCore;
using CA.Application.Services;
using CA.Application.IServices;

using CA.Application.DTOs;




namespace CA.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }
        //[Authorize(Roles = "Admin,User")]
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            var books = _bookService.GetAllBooks();
            return Ok(books);
        }
        //[Authorize (Roles= "Admin,User")]
        [HttpGet("{id}")]
        public IActionResult GetBook(Guid id)
        {
            var book = _bookService.GetBookById(id);
            return Ok(book);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost("AddBook")]
        public IActionResult AddBook(BookDTO book)
        {
            var add = _bookService.AddBook(book);
            return Ok(add);
        }
    }
}
