using HastaAnketiAPI.Cqrs.Command;
using HastaAnketiAPI.Cqrs.Queries;
using HastaAnketiAPI.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HastaAnketiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DepartmentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Department>>> GetDepartments()
        {
            var departments = await _mediator.Send(new GetAllDepartmentsQuery());
            return Ok(departments);
        }

        [HttpPost]
        public async Task<ActionResult<Department>> PostDepartment([FromBody] CreateDepartmentCommand command)
        {
            var department = await _mediator.Send(command);
            return Ok(department);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Department>> PutDepartment(int id, [FromBody] UpdateDepartmentCommand command)
        {
            var department = await _mediator.Send(command with { Id = id });
            if (department is null) return NotFound();
            return Ok(department);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            var result = await _mediator.Send(new DeleteDepartmentCommand(id));
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
