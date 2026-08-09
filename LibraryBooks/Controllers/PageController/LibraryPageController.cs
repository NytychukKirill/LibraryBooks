using Microsoft.AspNetCore.Mvc;

namespace LibraryBooks.Controllers.PageController
{
    [ApiController]
    [Route("/")]
    public class LibraryPageController : ControllerBase
    {
        private readonly IWebHostEnvironment env;

        public LibraryPageController(IWebHostEnvironment env)
        {
            this.env = env;
        }

        [HttpGet]
        public IActionResult Library()
        {
            var filePath = Path.Combine(env.WebRootPath, "library", "library.html");
            if(!System.IO.File.Exists(filePath))
            {
                return NotFound("library.html not found.");
            }
                return PhysicalFile(filePath, "text/html");
        }
    }
}
