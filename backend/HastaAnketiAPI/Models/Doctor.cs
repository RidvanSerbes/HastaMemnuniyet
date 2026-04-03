using System.Text.Json.Serialization;

namespace HastaAnketiAPI.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        [JsonIgnore]
        public string Password { get; set; } = string.Empty;

        public ICollection<Examination>? Examinations { get; set; }
    }
}