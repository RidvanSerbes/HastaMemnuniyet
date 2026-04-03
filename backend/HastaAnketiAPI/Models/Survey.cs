namespace HastaAnketiAPI.Models
{
    public class Survey
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string LanguageCode { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public ICollection<Question>? Questions { get; set; }
    }
}