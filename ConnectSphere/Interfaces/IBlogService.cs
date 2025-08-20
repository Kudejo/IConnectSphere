using ConnectSphere.Dtos.Blog;

namespace ConnectSphere.Interfaces
{
    public interface IBlogService
    {
        Task<ServiceResponse<List<GetPostDto>>> GetPost();
        Task<ServiceResponse<GetPostDto>> UpdatePost(UpdatePostDto request);
        Task<ServiceResponse<Post>> AddPost(CreatePostDto post);
        Task<ServiceResponse<Category>> CreateCategory(CreateCategoryDto request);
        Task<ServiceResponse<List<Comment>>> AddComments(AddCommentDto request);
        Task<ServiceResponse<List<GetPostDto>>> GetPostByCategory(int CategoryId);
        Task<ServiceResponse<string>> DeletePost(int PostId);
    }
}
