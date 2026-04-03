using MediatR;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Command
{
    public record CreateDoctorCommand(string FullName, string Specialty, string Password) : IRequest<Doctor>;
    public record UpdateDoctorCommand(int Id, string FullName, string Specialty, string Password) : IRequest<Doctor?>;
    public record DeleteDoctorCommand(int Id) : IRequest<bool>;

    public class CreateDoctorCommandHandler : IRequestHandler<CreateDoctorCommand, Doctor>
    {
        private readonly HospitalDbContext _context;
        public CreateDoctorCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Doctor> Handle(CreateDoctorCommand request, CancellationToken cancellationToken)
        {
            var doctor = new Doctor { FullName = request.FullName, Specialty = request.Specialty, Password = request.Password };
            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync(cancellationToken);
            return doctor;
        }
    }

    public class UpdateDoctorCommandHandler : IRequestHandler<UpdateDoctorCommand, Doctor?>
    {
        private readonly HospitalDbContext _context;
        public UpdateDoctorCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Doctor?> Handle(UpdateDoctorCommand request, CancellationToken cancellationToken)
        {
            var doctor = await _context.Doctors.FindAsync(new object[] { request.Id }, cancellationToken);
            if (doctor is null) return null;

            doctor.FullName = request.FullName;
            doctor.Specialty = request.Specialty;
            doctor.Password = request.Password;
            await _context.SaveChangesAsync(cancellationToken);
            return doctor;
        }
    }

    public class DeleteDoctorCommandHandler : IRequestHandler<DeleteDoctorCommand, bool>
    {
        private readonly HospitalDbContext _context;
        public DeleteDoctorCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<bool> Handle(DeleteDoctorCommand request, CancellationToken cancellationToken)
        {
            var doctor = await _context.Doctors.FindAsync(new object[] { request.Id }, cancellationToken);
            if (doctor is null) return false;

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
