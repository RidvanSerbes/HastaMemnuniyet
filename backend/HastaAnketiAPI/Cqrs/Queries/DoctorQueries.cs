using MediatR;
using Microsoft.EntityFrameworkCore;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Queries
{
    public class GetAllDoctorsQuery : IRequest<List<Doctor>> { }

    public class GetDoctorPerformanceQuery : IRequest<double?>
    {
        public int Id { get; set; }
    }

    public class GetAllDoctorsQueryHandler : IRequestHandler<GetAllDoctorsQuery, List<Doctor>>
    {
        private readonly HospitalDbContext _context;
        public GetAllDoctorsQueryHandler(HospitalDbContext context) => _context = context;

        public async Task<List<Doctor>> Handle(GetAllDoctorsQuery request, CancellationToken cancellationToken)
            => await _context.Doctors.ToListAsync(cancellationToken);
    }

    public class GetDoctorPerformanceQueryHandler : IRequestHandler<GetDoctorPerformanceQuery, double?>
    {
        private readonly HospitalDbContext _context;
        public GetDoctorPerformanceQueryHandler(HospitalDbContext context) => _context = context;

        public async Task<double?> Handle(GetDoctorPerformanceQuery request, CancellationToken cancellationToken)
        {
            var answers = await _context.Answers
                .Include(a => a.Examination)
                .Where(a => a.Examination != null && a.Examination.DoctorId == request.Id)
                .ToListAsync(cancellationToken);

            if (answers.Count == 0) return null;

            double total = 0;
            int count = 0;

            foreach (var answer in answers)
            {
                if (double.TryParse(answer.AnswerValue, out var score))
                {
                    total += score;
                    count++;
                }
            }

            return count == 0 ? null : total / count;
        }
    }
}
