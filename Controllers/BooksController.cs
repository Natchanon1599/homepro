using BookAPI.Interfaces.Books;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepositories _repo;

        public BooksController(IBookRepositories repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks([FromQuery] string keyword)
        {
            try
            {
                var books = await _repo.GetBooksAsync(keyword);
                return Ok(books);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
