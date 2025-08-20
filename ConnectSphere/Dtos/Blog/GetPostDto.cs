namespace ConnectSphere.Dtos.Blog
{
    public class GetPostDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public String? Category_Name { get; set; }
        public List<GetCommentsDto> Comments { get; set; } = new List<GetCommentsDto>(); // JSON string of comments
    }
}
