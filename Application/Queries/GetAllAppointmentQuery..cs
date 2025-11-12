using System.Collections.Generic;
using AppointmentService.Api.DTO;
using AppointmentService.Api.Models;
using MediatR;

namespace AppointmentService.Api.Queries
{
    public record GetAllAppointmentsQuery() : IRequest<IEnumerable<AppointmentDTO>>;
}
