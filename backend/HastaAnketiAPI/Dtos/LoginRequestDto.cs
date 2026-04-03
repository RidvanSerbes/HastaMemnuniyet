namespace HastaAnketiAPI.Dtos
{
    public class PatientLoginRequestDto
    {
        public string NationalId { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class DoctorLoginRequestDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
