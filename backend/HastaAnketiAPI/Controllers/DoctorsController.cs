using HastaAnketiAPI.Cqrs.Command;
using HastaAnketiAPI.Cqrs.Queries;
using HastaAnketiAPI.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HastaAnketiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DoctorsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Doctor>>> GetDoctors()
        {
            var doctors = await _mediator.Send(new GetAllDoctorsQuery());
            return Ok(doctors);
        }

        [HttpPost]
        public async Task<ActionResult<Doctor>> PostDoctor([FromBody] CreateDoctorCommand command)
        {
            var doctor = await _mediator.Send(command);
            return Ok(doctor);
        }

        [HttpGet("{id}/performance")]
        public async Task<ActionResult<double>> GetDoctorPerformance(int id)
        {
            var average = await _mediator.Send(new GetDoctorPerformanceQuery { Id = id });

            if (average is null)
            {
                return NotFound("Bu doktora ait henüz bir değerlendirme bulunmuyor.");
            }

            return Ok(average.Value);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Doctor>> PutDoctor(int id, [FromBody] UpdateDoctorCommand command)
        {
            var doctor = await _mediator.Send(command with { Id = id });
            if (doctor is null) return NotFound();
            return Ok(doctor);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDoctor(int id)
        {
            var result = await _mediator.Send(new DeleteDoctorCommand(id));
            if (!result) return NotFound();
            return NoContent();
        }
    }
}