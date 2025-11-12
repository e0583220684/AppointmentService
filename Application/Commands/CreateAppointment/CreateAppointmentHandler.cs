using AppointmentService.Api.Infrastructure.Repositories;
using AppointmentService.Api.Models;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using System;
using Microsoft.Extensions.Logging;
using AppointmentService.Api.Queries;
using MongoDB.Bson;

namespace AppointmentService.Api.Application.Commands.CreateAppointment
{

    public class CreateAppointmentHandler : IRequestHandler<CreateAppointmentCommand, ObjectId>
    {
        private readonly IAppointmentRepository _repository;
        private readonly ILogger<CreateAppointmentHandler> _logger;

        public CreateAppointmentHandler(IAppointmentRepository repository, ILogger<CreateAppointmentHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<ObjectId> Handle(CreateAppointmentCommand command, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("start creating new appointment for {PersonalId}: ", command.PersonalId);

                var appointment = new Appointment
                {
                    AppointmentId = ObjectId.GenerateNewId(),
                    PersonalId = command.PersonalId,
                    FirstName = command.FirstName,
                    LastName = command.LastName,
                    AppointmentDate = command.AppointmentDate,
                    Notes = command.Notes,
                };

                await _repository.CreateAppointment(appointment);
                _logger.LogError("finish creating appointment for {PersonalId}", command.PersonalId);

                return appointment.AppointmentId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating appointment for {PersonalId}", command.PersonalId);
                throw new Exception(); 
            }
        }
    }
}
