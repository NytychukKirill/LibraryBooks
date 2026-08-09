using Microsoft.AspNetCore.Mvc;
using LibraryBooks.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryBooks.Controllers.BookController
{
    [ApiController]
    [Route("books")]
    public class BookGetController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public BookGetController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetBook(Guid id)
        {
            var book = await context.Books.FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound(new { message = "Book not found." });
            }
            return Ok(book);
        }
    }
}
