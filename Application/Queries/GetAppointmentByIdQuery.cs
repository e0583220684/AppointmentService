using AppointmentService.Api.DTO;
using AppointmentService.Api.Models;
using MediatR;

namespace AppointmentService.Api.Queries
{
    public record GetAppointmentByIdQuery(long PersonalId) : IRequest<AppointmentDTO>;

}
