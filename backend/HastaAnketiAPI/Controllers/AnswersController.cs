using HastaAnketiAPI.Cqrs.Command;
using HastaAnketiAPI.Cqrs.Queries;
using HastaAnketiAPI.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HastaAnketiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnswersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AnswersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Answer>>> GetAnswers()
        {
            var answers = await _mediator.Send(new GetAllAnswersQuery());
            return Ok(answers);
        }

        [HttpPost]
        public async Task<ActionResult<Answer>> PostAnswer([FromBody] CreateAnswerCommand command)
        {
            var answer = await _mediator.Send(command);
            return Ok(answer);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Answer>> PutAnswer(int id, [FromBody] UpdateAnswerCommand command)
        {
            var answer = await _mediator.Send(command with { Id = id });
            if (answer is null) return NotFound();
            return Ok(answer);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAnswer(int id)
        {
            var result = await _mediator.Send(new DeleteAnswerCommand(id));
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
