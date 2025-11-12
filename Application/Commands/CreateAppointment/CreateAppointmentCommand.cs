using System;
using MediatR;
using MongoDB.Bson;

namespace AppointmentService.Api.Application.Commands.CreateAppointment
{
    public record CreateAppointmentCommand(
        long PersonalId,
        string FirstName,
        string LastName,
        DateTime AppointmentDate,
        string Notes
    ) : IRequest<ObjectId>;
}
