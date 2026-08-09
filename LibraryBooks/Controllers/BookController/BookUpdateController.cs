using Microsoft.AspNetCore.Mvc;
using LibraryBooks.Data;
using LibraryBooks.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryBooks.Controllers.BookController
{
    [ApiController]
    [Route("books")]
    public class BookUpdateController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public BookUpdateController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateBook(Guid id, [FromBody] Book updatedBook)
        {
            var existingBook = await context.Books.FirstOrDefaultAsync(b => b.Id == id);

            if (existingBook == null)
            {
                return NotFound(new { message = "Book not found." });
            }

            existingBook.Title = updatedBook.Title;
            existingBook.Author = updatedBook.Author;
            existingBook.Description = updatedBook.Description;

            await context.SaveChangesAsync();

            return Ok(new { message = "Book updated successfully." });
        }
    }
}