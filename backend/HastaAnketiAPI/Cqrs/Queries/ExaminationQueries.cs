using MediatR;
using Microsoft.EntityFrameworkCore;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Queries
{
    public class GetAllExaminationsQuery : IRequest<List<Examination>> { }

    public class GetAllExaminationsQueryHandler : IRequestHandler<GetAllExaminationsQuery, List<Examination>>
    {
        private readonly HospitalDbContext _context;
        public GetAllExaminationsQueryHandler(HospitalDbContext context) => _context = context;

        public async Task<List<Examination>> Handle(GetAllExaminationsQuery request, CancellationToken cancellationToken)
            => await _context.Examinations.ToListAsync(cancellationToken);
    }
}
