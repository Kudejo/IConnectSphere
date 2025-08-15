using System.Text.Json.Serialization;

namespace ConnectSphere.Dtos.E_store
{
    public class UpdateProductDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public string? ImageUrl { get; set; }
        public string? Category { get; set; } 
    }
}
