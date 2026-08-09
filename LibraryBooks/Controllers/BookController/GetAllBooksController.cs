using Microsoft.AspNetCore.Mvc;
using LibraryBooks.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryBooks.Controllers.BookController
{
    [ApiController]
    [Route("books")]
    public class GetAllBooksController : ControllerBase
    {
        public readonly ApplicationDbContext context;

        public GetAllBooksController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            var books = await context.Books.ToListAsync();
            return Ok(books);
        }
    }
}
