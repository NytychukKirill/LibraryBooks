using Microsoft.AspNetCore.Mvc;
using LibraryBooks.Data;
using LibraryBooks.Models;

namespace LibraryBooks.Controllers.BookController
{
    [ApiController]
    [Route("book/add")]
    public class BookCreateController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public BookCreateController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBook([FromBody] Book book)
        {
            book.Id = Guid.NewGuid();
            context.Books.Add(book);
            await context.SaveChangesAsync();
            return Ok(new { message = "Book created successfully.", id = book.Id });
        }
    }
}
