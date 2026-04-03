namespace HastaAnketiAPI.Models
{
    public class Answer
    {
        public int Id { get; set; }

        
        public string AnswerValue { get; set; } = string.Empty;

        
        public DateTime AnswerDate { get; set; }

        

        
        public int QuestionId { get; set; }
        public Question? Question { get; set; }

        
        
        public int ExaminationId { get; set; }
        public Examination? Examination { get; set; }
    }
}