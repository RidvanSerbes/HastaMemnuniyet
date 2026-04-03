using MediatR;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Command
{
    public record CreatePatientCommand(string NationalId, string FullName, string Gender, string ContactInfo, string Password, bool IsConsentGiven) : IRequest<Patient>;
    public record UpdatePatientCommand(int Id, string NationalId, string FullName, string Gender, string ContactInfo, string Password, bool IsConsentGiven) : IRequest<Patient?>;
    public record DeletePatientCommand(int Id) : IRequest<bool>;

    public class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, Patient>
    {
        private readonly HospitalDbContext _context;
        public CreatePatientCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Patient> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
        {
            var patient = new Patient
            {
                NationalId = request.NationalId,
                FullName = request.FullName,
                Gender = request.Gender,
                ContactInfo = request.ContactInfo,
                Password = request.Password,
                IsConsentGiven = request.IsConsentGiven
            };
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync(cancellationToken);
            return patient;
        }
    }

    public class UpdatePatientCommandHandler : IRequestHandler<UpdatePatientCommand, Patient?>
    {
        private readonly HospitalDbContext _context;
        public UpdatePatientCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Patient?> Handle(UpdatePatientCommand request, CancellationToken cancellationToken)
        {
            var patient = await _context.Patients.FindAsync(new object[] { request.Id }, cancellationToken);
            if (patient is null) return null;

            patient.NationalId = request.NationalId;
            patient.FullName = request.FullName;
            patient.Gender = request.Gender;
            patient.ContactInfo = request.ContactInfo;
            if (!string.IsNullOrWhiteSpace(request.Password))
                patient.Password = request.Password;
            patient.IsConsentGiven = request.IsConsentGiven;
            await _context.SaveChangesAsync(cancellationToken);
            return patient;
        }
    }

    public class DeletePatientCommandHandler : IRequestHandler<DeletePatientCommand, bool>
    {
        private readonly HospitalDbContext _context;
        public DeletePatientCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<bool> Handle(DeletePatientCommand request, CancellationToken cancellationToken)
        {
            var patient = await _context.Patients.FindAsync(new object[] { request.Id }, cancellationToken);
            if (patient is null) return false;

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
