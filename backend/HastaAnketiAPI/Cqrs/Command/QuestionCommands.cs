using MediatR;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Command
{
    public record CreateQuestionCommand(string Text, string QuestionType, int SurveyId) : IRequest<Question>;
    public record UpdateQuestionCommand(int Id, string Text, string QuestionType, int SurveyId) : IRequest<Question?>;
    public record DeleteQuestionCommand(int Id) : IRequest<bool>;

    public class CreateQuestionCommandHandler : IRequestHandler<CreateQuestionCommand, Question>
    {
        private readonly HospitalDbContext _context;
        public CreateQuestionCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Question> Handle(CreateQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = new Question { Text = request.Text, QuestionType = request.QuestionType, SurveyId = request.SurveyId };
            _context.Questions.Add(question);
            await _context.SaveChangesAsync(cancellationToken);
            return question;
        }
    }

    public class UpdateQuestionCommandHandler : IRequestHandler<UpdateQuestionCommand, Question?>
    {
        private readonly HospitalDbContext _context;
        public UpdateQuestionCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Question?> Handle(UpdateQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = await _context.Questions.FindAsync(new object[] { request.Id }, cancellationToken);
            if (question is null) return null;

            question.Text = request.Text;
            question.QuestionType = request.QuestionType;
            question.SurveyId = request.SurveyId;
            await _context.SaveChangesAsync(cancellationToken);
            return question;
        }
    }

    public class DeleteQuestionCommandHandler : IRequestHandler<DeleteQuestionCommand, bool>
    {
        private readonly HospitalDbContext _context;
        public DeleteQuestionCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<bool> Handle(DeleteQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = await _context.Questions.FindAsync(new object[] { request.Id }, cancellationToken);
            if (question is null) return false;

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
