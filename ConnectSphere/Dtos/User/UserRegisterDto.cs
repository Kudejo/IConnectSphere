namespace ConnectSphere.Dtos.User
{
    public class UserRegisterDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; } = UserRole.Customer;
    }
}
