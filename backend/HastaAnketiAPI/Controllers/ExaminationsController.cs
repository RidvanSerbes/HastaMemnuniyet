using HastaAnketiAPI.Cqrs.Command;
using HastaAnketiAPI.Cqrs.Queries;
using HastaAnketiAPI.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HastaAnketiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExaminationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ExaminationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Examination>>> GetExaminations()
        {
            var examinations = await _mediator.Send(new GetAllExaminationsQuery());
            return Ok(examinations);
        }

        [HttpPost]
        public async Task<ActionResult<Examination>> PostExamination([FromBody] CreateExaminationCommand command)
        {
            var examination = await _mediator.Send(command);
            return Ok(examination);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Examination>> PutExamination(int id, [FromBody] UpdateExaminationCommand command)
        {
            var examination = await _mediator.Send(command with { Id = id });
            if (examination is null) return NotFound();
            return Ok(examination);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteExamination(int id)
        {
            var result = await _mediator.Send(new DeleteExaminationCommand(id));
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
