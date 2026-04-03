using HastaAnketiAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HastaAnketiAPI.Data
{
    
    public class HospitalDbContext : DbContext
    {
        
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options) : base(options)
        {
        }

        
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Department> Departments { get; set; }

        public DbSet<Examination> Examinations { get; set; }
        public DbSet<Survey> Surveys { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
    }
}