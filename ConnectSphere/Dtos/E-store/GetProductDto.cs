namespace ConnectSphere.Dtos.E_store
{
    public class GetProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Review { get; set; }
        public Enums? Rating { get; set; } = null;
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public string? Category { get; set; }
        public object Vendor_Name { get; internal set; }
    }
}
