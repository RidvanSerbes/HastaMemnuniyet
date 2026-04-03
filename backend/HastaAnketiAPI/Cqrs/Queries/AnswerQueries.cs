using MediatR;
using Microsoft.EntityFrameworkCore;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Queries
{
    public class GetAllAnswersQuery : IRequest<List<Answer>> { }

    public class GetAllAnswersQueryHandler : IRequestHandler<GetAllAnswersQuery, List<Answer>>
    {
        private readonly HospitalDbContext _context;
        public GetAllAnswersQueryHandler(HospitalDbContext context) => _context = context;

        public async Task<List<Answer>> Handle(GetAllAnswersQuery request, CancellationToken cancellationToken)
            => await _context.Answers.ToListAsync(cancellationToken);
    }
}
