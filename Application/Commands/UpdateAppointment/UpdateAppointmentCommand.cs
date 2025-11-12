using System;
using MediatR;

namespace AppointmentService.Api.Application.Commands.UpdateAppointment
{
    public record UpdateAppointmentCommand(long PersonalId,
        string FirstName,
        string LastName,
        DateTime AppointmentDate,
        string Notes) : IRequest<Unit>;

}
