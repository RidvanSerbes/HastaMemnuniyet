using MediatR;
using Microsoft.EntityFrameworkCore;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Queries
{
    public class GetAllPatientsQuery : IRequest<List<Patient>> { }

    public class GetAllPatientsQueryHandler : IRequestHandler<GetAllPatientsQuery, List<Patient>>
    {
        private readonly HospitalDbContext _context;
        public GetAllPatientsQueryHandler(HospitalDbContext context) => _context = context;

        public async Task<List<Patient>> Handle(GetAllPatientsQuery request, CancellationToken cancellationToken)
            => await _context.Patients.ToListAsync(cancellationToken);
    }
}
