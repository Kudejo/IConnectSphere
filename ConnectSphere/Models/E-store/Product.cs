namespace ConnectSphere.Models.E_store
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Review { get; set; }
        public Enums? Rating { get; set; } = null; 
        public double Price { get; set; }
        public string? ImageUrl { get; set; }
        public string? Category { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public vendor Vendor { get; set; }
        public List<Customer>? OrderedBy { get; set; } = new List<Customer>();
    }
}
