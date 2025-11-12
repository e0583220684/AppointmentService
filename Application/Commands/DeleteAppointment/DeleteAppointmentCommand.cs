using MediatR;

namespace AppointmentService.Api.Application.Commands.DeleteAppointment
{
    public record DeleteAppointmentCommand(long PersonalId) : IRequest<Unit>;

}
