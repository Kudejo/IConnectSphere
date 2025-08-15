namespace ConnectSphere.Dtos.E_store
{
    public class CustomerCreateDto
    {
        public string Name { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public double? wallet { get; set; } = 0.00;
    }
}
