namespace ConnectSphere.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; } = UserRole.Customer;
        public vendor? Vendor { get; set; }
        public Customer? Customer { get; set; }
        public List<Post>? Post { get; set; } = new List<Post>();
        public List<Comment>? Comment { get; set; } = new List<Comment>();
    }
}
