using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using AppointmentService.Api.Queries;
using AppointmentService.Api.Application.Commands.CreateAppointment;
using AppointmentService.Api.Application.Commands.UpdateAppointment;
using AppointmentService.Api.Application.Commands.DeleteAppointment;

namespace Appointments.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AppointmentsController(IMediator mediator) => _mediator = mediator;

        [HttpPost, Route("CreateAppointment")]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }
        [HttpGet, Route("GetAllAppointment")]
        public async Task<IActionResult> GetAllAppointment()
        {
            var appointments = await _mediator.Send(new GetAllAppointmentsQuery());
            return Ok(appointments);
        }

        [HttpGet, Route("GetAppointmentById")]
        public async Task<IActionResult> GetAppointmentById(long personalId)
        {
            var result = await _mediator.Send(new GetAppointmentByIdQuery(personalId));
            return Ok(result);
        }

        [HttpPut, Route("UpdateAppointment/{id}")]
        public async Task<IActionResult> UpdateAppointment(long personalId, [FromBody] UpdateAppointmentCommand command)
        {
            if (personalId != command.PersonalId)
                return BadRequest();

            await _mediator.Send(command);
            return NoContent();
        }

        [HttpDelete, Route("DeleteAppointment/{id}")]
        public async Task<IActionResult> DeleteAppointment(long personalId)
        {
            await _mediator.Send(new DeleteAppointmentCommand(personalId));
            return NoContent();
        }
    }
}
