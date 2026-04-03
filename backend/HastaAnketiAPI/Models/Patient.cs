using System.Text.Json.Serialization;

namespace HastaAnketiAPI.Models
{
    public class Patient
    {
        public int Id { get; set; }

        
        public string NationalId { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public string ContactInfo { get; set; } = string.Empty;

        [JsonIgnore]
        public string Password { get; set; } = string.Empty;

        
        public bool IsConsentGiven { get; set; }
        public ICollection<Examination>? Examinations { get; set; }
    }
}