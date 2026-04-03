using HastaAnketiAPI.Cqrs.Command;
using HastaAnketiAPI.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HastaAnketiAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("patient/login")]
        public async Task<ActionResult<LoginResponseDto>> PatientLogin([FromBody] PatientLoginRequestDto dto)
        {
            var result = await _mediator.Send(new LoginPatientCommand(dto.NationalId, dto.Password));
            if (result is null) return Unauthorized("TC kimlik numarası veya şifre hatalı.");
            return Ok(result);
        }

        [HttpPost("doctor/login")]
        public async Task<ActionResult<LoginResponseDto>> DoctorLogin([FromBody] DoctorLoginRequestDto dto)
        {
            var result = await _mediator.Send(new LoginDoctorCommand(dto.FullName, dto.Password));
            if (result is null) return Unauthorized("Ad veya şifre hatalı.");
            return Ok(result);
        }
    }
}
