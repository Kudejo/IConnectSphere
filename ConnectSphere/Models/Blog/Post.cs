namespace ConnectSphere.Models.Blog
{
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public Category? Category { get; set; }
        public int? CategoryId { get; set; }
        public User user { get; set; }
        public int UserId { get; set; } 
        public List<Comment>? Comments { get; set; } = new List<Comment>();

    }
}
