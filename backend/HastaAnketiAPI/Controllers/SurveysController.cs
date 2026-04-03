using HastaAnketiAPI.Cqrs.Command;
using HastaAnketiAPI.Cqrs.Queries;
using HastaAnketiAPI.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HastaAnketiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveysController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SurveysController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Survey>>> GetSurveys()
        {
            var surveys = await _mediator.Send(new GetAllSurveysQuery());
            return Ok(surveys);
        }

        [HttpPost]
        public async Task<ActionResult<Survey>> PostSurvey([FromBody] CreateSurveyCommand command)
        {
            var survey = await _mediator.Send(command);
            return Ok(survey);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Survey>> PutSurvey(int id, [FromBody] UpdateSurveyCommand command)
        {
            var survey = await _mediator.Send(command with { Id = id });
            if (survey is null) return NotFound();
            return Ok(survey);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSurvey(int id)
        {
            var result = await _mediator.Send(new DeleteSurveyCommand(id));
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
