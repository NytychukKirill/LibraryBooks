using Microsoft.AspNetCore.Mvc;

namespace LibraryBooks.Controllers.PageController
{
    [ApiController]
    [Route("book")]
    public class AddBookPageController : ControllerBase
    {
        private readonly IWebHostEnvironment env;

        public AddBookPageController(IWebHostEnvironment env)
        {
            this.env = env;
        }

        [HttpGet("add")]
        public IActionResult AddBook()
        {
            var filePath = Path.Combine(env.WebRootPath, "addBook", "addBook.html");
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("addBook.html not found.");
            }
            return PhysicalFile(filePath, "text/html");
        }
    }
}
