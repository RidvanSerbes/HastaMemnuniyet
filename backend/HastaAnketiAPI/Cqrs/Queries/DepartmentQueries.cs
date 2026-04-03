using MediatR;
using Microsoft.EntityFrameworkCore;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Queries
{
    public class GetAllDepartmentsQuery : IRequest<List<Department>> { }

    public class GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQuery, List<Department>>
    {
        private readonly HospitalDbContext _context;
        public GetAllDepartmentsQueryHandler(HospitalDbContext context) => _context = context;

        public async Task<List<Department>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
            => await _context.Departments.ToListAsync(cancellationToken);
    }
}
