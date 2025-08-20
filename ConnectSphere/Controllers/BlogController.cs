using Microsoft.AspNetCore.Mvc;
using ConnectSphere.Dtos.Blog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace ConnectSphere.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlogController : ControllerBase
    {
        private readonly IBlogService _blogService;
        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }
        [HttpGet("posts")]
        public async Task<ActionResult<ServiceResponse<List<GetPostDto>>>> GetPosts()
        {
            var response = await _blogService.GetPost();
            if (response.Success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
        [Authorize]
        [HttpPost("add-post")]
        public async Task<ActionResult<ServiceResponse<Post>>> AddPost(CreatePostDto post)
        {
            var response = await _blogService.AddPost(post);
            if (response.Success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
        [Authorize]
        [HttpPost("create-category")]
        public async Task<ActionResult<ServiceResponse<Category>>> CreateCategory(CreateCategoryDto request)
        {
            var response = await _blogService.CreateCategory(request);
            if (response.Success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
        [HttpGet("posts/category/{categoryId}")]
        public async Task<ActionResult<ServiceResponse<List<GetPostDto>>>> GetPostsByCategory(int categoryId)
        {
            var response = await _blogService.GetPostByCategory(categoryId);
            if (response.Success)
            {
                return Ok(response);
            }
            return NotFound(response);
        }
        [Authorize]
        [HttpDelete("delete-post/{postId}")]
        public async Task<ActionResult<ServiceResponse<string>>> DeletePost(int postId)
        {
            var response = await _blogService.DeletePost(postId);
            if (response.Success)
            {
                return Ok(response);
            }
            return NotFound(response);
        }
        [Authorize]
        [HttpPost("Add-Comment/{postId}")]
        public async Task<ActionResult<ServiceResponse<List<Comment>>>> AddComments(AddCommentDto request)
        {
            var response = await _blogService.AddComments(request);
            if (response.Success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
        [Authorize]
        [HttpPut("update-post")]
        public async Task<ActionResult<ServiceResponse<GetPostDto>>> UpdatePost(UpdatePostDto request)
        {
            var response = await _blogService.UpdatePost(request);
            if (response.Success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
    }
}
