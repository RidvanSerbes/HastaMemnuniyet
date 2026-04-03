using MediatR;
using Microsoft.EntityFrameworkCore;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Queries
{
    public class GetAllQuestionsQuery : IRequest<List<Question>> { }

    public class GetAllQuestionsQueryHandler : IRequestHandler<GetAllQuestionsQuery, List<Question>>
    {
        private readonly HospitalDbContext _context;
        public GetAllQuestionsQueryHandler(HospitalDbContext context) => _context = context;

        public async Task<List<Question>> Handle(GetAllQuestionsQuery request, CancellationToken cancellationToken)
            => await _context.Questions.ToListAsync(cancellationToken);
    }
}
