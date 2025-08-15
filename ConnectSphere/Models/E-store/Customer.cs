namespace ConnectSphere.Models.E_store
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<Product>? OrderedProducts { get; set; } = new List<Product>();
        public string? Address { get; set; }
        public double? wallet { get; set; } = 0.00;
        public User User { get; set; }
        public int UserId { get; set; }
    }
}
