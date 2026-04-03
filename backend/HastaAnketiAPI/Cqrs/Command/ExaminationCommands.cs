using MediatR;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Command
{
    public record CreateExaminationCommand(int PatientId, int DoctorId, int DepartmentId) : IRequest<Examination>;
    public record UpdateExaminationCommand(int Id, int PatientId, int DoctorId, int DepartmentId) : IRequest<Examination?>;
    public record DeleteExaminationCommand(int Id) : IRequest<bool>;

    public class CreateExaminationCommandHandler : IRequestHandler<CreateExaminationCommand, Examination>
    {
        private readonly HospitalDbContext _context;
        public CreateExaminationCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Examination> Handle(CreateExaminationCommand request, CancellationToken cancellationToken)
        {
            var examination = new Examination
            {
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                DepartmentId = request.DepartmentId,
                ExaminationDate = DateTime.Now
            };
            _context.Examinations.Add(examination);
            await _context.SaveChangesAsync(cancellationToken);
            return examination;
        }
    }

    public class UpdateExaminationCommandHandler : IRequestHandler<UpdateExaminationCommand, Examination?>
    {
        private readonly HospitalDbContext _context;
        public UpdateExaminationCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Examination?> Handle(UpdateExaminationCommand request, CancellationToken cancellationToken)
        {
            var examination = await _context.Examinations.FindAsync(new object[] { request.Id }, cancellationToken);
            if (examination is null) return null;

            examination.PatientId = request.PatientId;
            examination.DoctorId = request.DoctorId;
            examination.DepartmentId = request.DepartmentId;
            await _context.SaveChangesAsync(cancellationToken);
            return examination;
        }
    }

    public class DeleteExaminationCommandHandler : IRequestHandler<DeleteExaminationCommand, bool>
    {
        private readonly HospitalDbContext _context;
        public DeleteExaminationCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<bool> Handle(DeleteExaminationCommand request, CancellationToken cancellationToken)
        {
            var examination = await _context.Examinations.FindAsync(new object[] { request.Id }, cancellationToken);
            if (examination is null) return false;

            _context.Examinations.Remove(examination);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
