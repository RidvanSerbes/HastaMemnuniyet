using HastaAnketiAPI.Cqrs.Command;
using HastaAnketiAPI.Cqrs.Queries;
using HastaAnketiAPI.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HastaAnketiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PatientsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Patient>>> GetPatients()
        {
            var patients = await _mediator.Send(new GetAllPatientsQuery());
            return Ok(patients);
        }

        [HttpPost]
        public async Task<ActionResult<Patient>> PostPatient([FromBody] CreatePatientCommand command)
        {
            var patient = await _mediator.Send(command);
            return Ok(patient);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Patient>> PutPatient(int id, [FromBody] UpdatePatientCommand command)
        {
            var patient = await _mediator.Send(command with { Id = id });
            if (patient is null) return NotFound();
            return Ok(patient);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePatient(int id)
        {
            var result = await _mediator.Send(new DeletePatientCommand(id));
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
