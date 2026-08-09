using Microsoft.AspNetCore.Mvc;
using LibraryBooks.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryBooks.Controllers.BookController
{
    [ApiController]
    [Route("books")] 
    public class BookDeleteController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public BookDeleteController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteBook(Guid id)
        {
            var book = await context.Books.FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound(new { message = "Book not found." });
            }

            context.Books.Remove(book);

            await context.SaveChangesAsync();

            return Ok(new { message = "Book deleted successfully." });
        }
    }
}