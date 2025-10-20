using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BookAPI.Models.Actions;

namespace BookAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LikesController : ControllerBase
    {
        private readonly Interfaces.Actions.ILikeRepositories _repo;
        public LikesController(Interfaces.Actions.ILikeRepositories likeRepo)
        {
            _repo = likeRepo;
        }

        [HttpPost]
        public async Task<IActionResult> AddLike([FromBody] Models.Actions.Like like)
        {
            try
            {
                await _repo.AddLikeAsync(like);
                return Ok(new { Message = "Like added successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while adding the like.");
            }
        }
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetLikesByUser(string userId)
        {
            try
            {
                var likes = await _repo.GetLikesByUserAsync(userId);
                return Ok(likes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpDelete("{userId}/{isbn13}")]
        public async Task<IActionResult> RemoveLike(string userId, string isbn13)
        {
            try
            {
                var result = await _repo.RemoveLikeAsync(userId, isbn13);
                if (result)
                {
                    return Ok(new { Message = "Like removed successfully" });
                }
                else
                {
                    return NotFound(new { Message = "Like not found" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }

        }
    }
}
