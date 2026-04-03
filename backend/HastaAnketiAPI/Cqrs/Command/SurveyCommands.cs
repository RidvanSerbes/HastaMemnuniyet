using MediatR;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Command
{
    public record CreateSurveyCommand(string Title, string LanguageCode) : IRequest<Survey>;
    public record UpdateSurveyCommand(int Id, string Title, string LanguageCode) : IRequest<Survey?>;
    public record DeleteSurveyCommand(int Id) : IRequest<bool>;

    public class CreateSurveyCommandHandler : IRequestHandler<CreateSurveyCommand, Survey>
    {
        private readonly HospitalDbContext _context;
        public CreateSurveyCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Survey> Handle(CreateSurveyCommand request, CancellationToken cancellationToken)
        {
            var survey = new Survey { Title = request.Title, LanguageCode = request.LanguageCode, CreatedAt = DateTime.Now };
            _context.Surveys.Add(survey);
            await _context.SaveChangesAsync(cancellationToken);
            return survey;
        }
    }

    public class UpdateSurveyCommandHandler : IRequestHandler<UpdateSurveyCommand, Survey?>
    {
        private readonly HospitalDbContext _context;
        public UpdateSurveyCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Survey?> Handle(UpdateSurveyCommand request, CancellationToken cancellationToken)
        {
            var survey = await _context.Surveys.FindAsync(new object[] { request.Id }, cancellationToken);
            if (survey is null) return null;

            survey.Title = request.Title;
            survey.LanguageCode = request.LanguageCode;
            await _context.SaveChangesAsync(cancellationToken);
            return survey;
        }
    }

    public class DeleteSurveyCommandHandler : IRequestHandler<DeleteSurveyCommand, bool>
    {
        private readonly HospitalDbContext _context;
        public DeleteSurveyCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<bool> Handle(DeleteSurveyCommand request, CancellationToken cancellationToken)
        {
            var survey = await _context.Surveys.FindAsync(new object[] { request.Id }, cancellationToken);
            if (survey is null) return false;

            _context.Surveys.Remove(survey);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
