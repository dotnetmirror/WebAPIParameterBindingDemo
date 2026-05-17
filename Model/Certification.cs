namespace WebAPIParameterBindingDemo.Model
{
    public class Certification
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Fee { get; set; }
        public int AvailableSlots { get; set; }
    }
}
