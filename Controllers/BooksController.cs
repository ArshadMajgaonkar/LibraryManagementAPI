using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _bookRepository;

        public BooksController(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        [HttpGet]
        public IActionResult GetBooks()
        {
            var books =
                _bookRepository.GetAllBooks();

            return Ok(books);
        }

        [HttpPost]
        [Route("AddBook")]
        public IActionResult AddBook(Book Book)
        {
            // Implementation for adding a book would go here

            int isSuccess = _bookRepository.AddBookDAO(Book);
            if (isSuccess > 0)
            {
                return Ok("Book added successfully.");
            }
            else
            {
                return StatusCode(500, "Failed to add the book.");
            }
        }

        [HttpPut]
        [Route("UpdateBook")]
        public IActionResult UpdateBook(Book Book)
        {
            int isSuccess = _bookRepository.UpdateBookDAO(Book);
            if (isSuccess > 0)
            {
                return Ok("Book updated successfully. BookId = " + Book.bookId);
            }
            else
            {
                return StatusCode(500, "Failed to add the book.");
            }
        }
    }
}
