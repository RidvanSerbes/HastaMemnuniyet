using MediatR;
using HastaAnketiAPI.Data;
using HastaAnketiAPI.Models;

namespace HastaAnketiAPI.Cqrs.Command
{
    public record CreateAnswerCommand(string AnswerValue, int QuestionId, int ExaminationId) : IRequest<Answer>;
    public record UpdateAnswerCommand(int Id, string AnswerValue, int QuestionId, int ExaminationId) : IRequest<Answer?>;
    public record DeleteAnswerCommand(int Id) : IRequest<bool>;

    public class CreateAnswerCommandHandler : IRequestHandler<CreateAnswerCommand, Answer>
    {
        private readonly HospitalDbContext _context;
        public CreateAnswerCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Answer> Handle(CreateAnswerCommand request, CancellationToken cancellationToken)
        {
            var answer = new Answer
            {
                AnswerValue = request.AnswerValue,
                QuestionId = request.QuestionId,
                ExaminationId = request.ExaminationId,
                AnswerDate = DateTime.Now
            };
            _context.Answers.Add(answer);
            await _context.SaveChangesAsync(cancellationToken);
            return answer;
        }
    }

    public class UpdateAnswerCommandHandler : IRequestHandler<UpdateAnswerCommand, Answer?>
    {
        private readonly HospitalDbContext _context;
        public UpdateAnswerCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<Answer?> Handle(UpdateAnswerCommand request, CancellationToken cancellationToken)
        {
            var answer = await _context.Answers.FindAsync(new object[] { request.Id }, cancellationToken);
            if (answer is null) return null;

            answer.AnswerValue = request.AnswerValue;
            answer.QuestionId = request.QuestionId;
            answer.ExaminationId = request.ExaminationId;
            await _context.SaveChangesAsync(cancellationToken);
            return answer;
        }
    }

    public class DeleteAnswerCommandHandler : IRequestHandler<DeleteAnswerCommand, bool>
    {
        private readonly HospitalDbContext _context;
        public DeleteAnswerCommandHandler(HospitalDbContext context) => _context = context;

        public async Task<bool> Handle(DeleteAnswerCommand request, CancellationToken cancellationToken)
        {
            var answer = await _context.Answers.FindAsync(new object[] { request.Id }, cancellationToken);
            if (answer is null) return false;

            _context.Answers.Remove(answer);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
