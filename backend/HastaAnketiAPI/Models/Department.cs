namespace HastaAnketiAPI.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string FloorNumber { get; set; } = string.Empty;
        public ICollection<Doctor>? Doctors { get; set; }
    }
}