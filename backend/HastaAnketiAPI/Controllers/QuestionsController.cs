using HastaAnketiAPI.Cqrs.Command;
using HastaAnketiAPI.Cqrs.Queries;
using HastaAnketiAPI.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HastaAnketiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public QuestionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Question>>> GetQuestions()
        {
            var questions = await _mediator.Send(new GetAllQuestionsQuery());
            return Ok(questions);
        }

        [HttpPost]
        public async Task<ActionResult<Question>> PostQuestion([FromBody] CreateQuestionCommand command)
        {
            var question = await _mediator.Send(command);
            return Ok(question);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Question>> PutQuestion(int id, [FromBody] UpdateQuestionCommand command)
        {
            var question = await _mediator.Send(command with { Id = id });
            if (question is null) return NotFound();
            return Ok(question);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteQuestion(int id)
        {
            var result = await _mediator.Send(new DeleteQuestionCommand(id));
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
