using MediatR;
using Microsoft.EntityFrameworkCore;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Queries
{
    public class GetAllSurveysQuery : IRequest<List<Survey>> { }

    public class GetAllSurveysQueryHandler : IRequestHandler<GetAllSurveysQuery, List<Survey>>
    {
        private readonly HospitalDbContext _context;
        public GetAllSurveysQueryHandler(HospitalDbContext context) => _context = context;

        public async Task<List<Survey>> Handle(GetAllSurveysQuery request, CancellationToken cancellationToken)
            => await _context.Surveys.ToListAsync(cancellationToken);
    }
}
