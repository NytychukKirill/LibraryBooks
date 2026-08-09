using Microsoft.AspNetCore.Mvc;

namespace LibraryBooks.Controllers.PageController
{
    [ApiController]
    [Route("book/edit")]
    public class EditBookPageController : ControllerBase
    {
        private readonly IWebHostEnvironment env;

        public EditBookPageController(IWebHostEnvironment env)
        {
            this.env = env;
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetEditBookPage(Guid id)
        {
            var filePath = Path.Combine(env.WebRootPath, "editBook", "editBook.html");
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("editBook.html not found.");
            }
            return PhysicalFile(filePath, "text/html");
        }
    }
}