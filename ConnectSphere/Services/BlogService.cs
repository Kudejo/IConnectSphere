using ConnectSphere.Data;
using ConnectSphere.Dtos;
using System.Security.Claims;

namespace ConnectSphere.Services
{
    public class BlogService : IBlogService
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public BlogService(DataContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor=httpContextAccessor;
        }

        private int GetUserId() => int.Parse(_httpContextAccessor.HttpContext!.User
            .FindFirstValue(ClaimTypes.NameIdentifier)!);
        public async Task<ServiceResponse<List<GetPostDto>>> GetPost()
        {
            var response = new ServiceResponse<List<GetPostDto>>();
            try
            {
                var posts = await _context.Posts
                    .Include(p => p.user)
                    .Include(p => p.Category)
                    .Include(p => p.Comments)
                    .ToListAsync();
                response.Data = _mapper.Map<List<GetPostDto>>(posts);
                response.Message = "Posts retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ServiceResponse<Post>> AddPost(CreatePostDto post)
        {
            var response = new ServiceResponse<Post>();
            try
            {
                var newPost = _mapper.Map<Post>(post);
                newPost.user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == GetUserId());
                await _context.Posts.AddAsync(newPost);
                await _context.SaveChangesAsync();

                response.Data = _mapper.Map<Post>(newPost);
                response.Message = "Post added successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ServiceResponse<Category>> CreateCategory(CreateCategoryDto request)
        {
            var response = new ServiceResponse<Category>();
            try
            {
                var newCategory = _mapper.Map<Category>(request);
                _context.Category.AddAsync(newCategory);
                _context.SaveChangesAsync();

                response.Data = newCategory;
                response.Message = "Category created successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ServiceResponse<List<Comment>>> AddComments(AddCommentDto request)
        {
            var response = new ServiceResponse<List<Comment>>();
            try
            {
                var post = await _context.Posts
                    .Include(p => p.Comments)
                    .FirstOrDefaultAsync(p => p.Id == request.PostId);

                if (post == null)
                {
                    response.Success = false;
                    response.Message = "Post not found.";
                    return response;
                }
                var newComment = _mapper.Map<Comment>(request);
                newComment.User = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == GetUserId());

                post.Comments.Add(newComment);
                await _context.SaveChangesAsync();

                response.Data = post.Comments;
                response.Message = "Comment added successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;

        }

        public async Task<ServiceResponse<List<GetPostDto>>> GetPostByCategory(int request)
        {
            var response = new ServiceResponse<List<GetPostDto>>();
            try
            {
                var posts = await _context.Posts
                    .Where(p => p.CategoryId == request)
                    .ToListAsync();

                response.Data = _mapper.Map<List<GetPostDto>>(posts);
                response.Message = "Posts by category retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ServiceResponse<string>> DeletePost(int PostId)
        {
            var response = new ServiceResponse<string>();
            try
            {
                var post = await _context.Posts.FirstOrDefaultAsync(p => p.Id == PostId && p.UserId == GetUserId()) ;
                if (post == null)
                {
                    response.Success = false;
                    response.Message = "Post not found.";
                    return response;
                }
                _context.Posts.Remove(post);
                _context.SaveChangesAsync();
                response.Data = "Post deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ServiceResponse<GetPostDto>> UpdatePost(UpdatePostDto request)
        {
            var response = new ServiceResponse<GetPostDto>();
            try { 
                var post = await _context.Posts
                    .Include(p => p.user)
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == request.Id && p.UserId == GetUserId());
                if (post == null)
                {
                    response.Success = false;
                    response.Message = "Post not found.";
                    return response;
                }
                post.Title = request.Title;
                post.Content = request.Content;
                post.CategoryId = request.CategoryId;
                _context.Posts.Update(post);
                await _context.SaveChangesAsync();
                response.Data = _mapper.Map<GetPostDto>(post);
                response.Message = "Post updated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
    }
}
