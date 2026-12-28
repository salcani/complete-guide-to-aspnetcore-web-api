using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using my_books.Data.Services;
using my_books.Data.ViewModels;
using my_books.Data.ViewModels.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace my_books.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        public BooksService _booksService;
        public BooksController(BooksService booksService)
        {
            _booksService = booksService;
        }

        [Authorize(Roles = UserRoles.Author)]
        [HttpGet("get-all-books")]
        public IActionResult GetAllBooks()
        {
            var allBooks = _booksService.GetAllBooks();
            return Ok(allBooks);
        }

        [Authorize(Roles = UserRoles.Author)] //new
        [HttpGet("filter-books")]
        public IActionResult FilterBooks(
            string genre = null,
            bool? isRead = null,
            int? minRate = null,
            string sortBy = null)
        {
            if (minRate.HasValue)
            {
                if (minRate.Value < 1 || minRate.Value > 5)
                {
                    return BadRequest("Rating must be between 1 and 5.");
                }
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                sortBy = sortBy.Trim().ToLower();

                if (sortBy != "title" &&
                    sortBy != "rating" &&
                    sortBy != "dateadded")
                {
                    return BadRequest("Invalid sorting option. Use title, rating or dateadded.");
                }
            }

            var filteredBooks = _booksService.FilterBooks(
                genre, isRead, minRate, sortBy);

            return Ok(filteredBooks);
        }

        [Authorize(Roles = UserRoles.Admin)]
        [HttpGet("get-book-by-id/{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = _booksService.GetBookById(id);
            return Ok(book);
        }

        [HttpPost("add-book-with-authors")]
        public IActionResult AddBook([FromBody] BookVM book)
        {
            _booksService.AddBookWithAuthors(book);
            return Ok();
        }

        [HttpPut("update-book-by-id/{id}")]
        public IActionResult UpdateBookById(int id, [FromBody] BookVM book)
        {
            var updatedBook = _booksService.UpdateBookById(id, book);
            return Ok(updatedBook);
        }

        [HttpDelete("delete-book-by-id/{id}")]
        public IActionResult DeleteBookById(int id)
        {
            _booksService.DeleteBookById(id);
            return Ok();
        }
    }
}
