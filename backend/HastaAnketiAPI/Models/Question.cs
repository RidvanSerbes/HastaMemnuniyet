namespace HastaAnketiAPI.Models
{
    public class Question
    {
        public int Id { get; set; }

        
        public string Text { get; set; } = string.Empty;

        public string QuestionType { get; set; } = string.Empty;
        
        public int SurveyId { get; set; }
        public Survey? Survey { get; set; } 
    }
}