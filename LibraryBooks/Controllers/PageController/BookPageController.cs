namespace LibraryBooks.Controllers.PageController
{
    using Microsoft.AspNetCore.Mvc;

    namespace LibraryBooks.Controllers.BookController
    {
        [ApiController]
        [Route("book")]
        public class BookPageController : ControllerBase
        {
            private readonly IWebHostEnvironment env;

            public BookPageController(IWebHostEnvironment env)
            {
                this.env = env;
            }

            [HttpGet("{id:guid}")]
            public IActionResult GetBookPage(Guid id)
            {
                var filePath = Path.Combine(env.WebRootPath, "book", "book.html");
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("book.html not found.");
                }
                return PhysicalFile(filePath, "text/html");
            }
        }
    }
}
