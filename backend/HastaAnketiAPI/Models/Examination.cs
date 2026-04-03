namespace HastaAnketiAPI.Models
{
    public class Examination
    {
        public int Id { get; set; }

        
        public DateTime ExaminationDate { get; set; }

        

        
        public int PatientId { get; set; }
        public Patient? Patient { get; set; } 

        
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; } 

        
        public int DepartmentId { get; set; }
        public Department? Department { get; set; } 
    }
}