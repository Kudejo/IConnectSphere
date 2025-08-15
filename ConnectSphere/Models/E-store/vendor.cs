namespace ConnectSphere.Models.E_store
{
    public class vendor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ContactInfo { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<Product> Products { get; set; } = new List<Product>();
        public User User { get; set; }
        public int UserId { get; set; }
    }
}
