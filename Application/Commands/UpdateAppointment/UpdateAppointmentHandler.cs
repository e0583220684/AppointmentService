using AppointmentService.Api.Infrastructure.Repositories;
using AppointmentService.Api.Models;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using System;
using MongoDB.Driver;
using Microsoft.Extensions.Logging;

namespace AppointmentService.Api.Application.Commands.UpdateAppointment
{
    public class UpdateAppointmentHandler : IRequestHandler<UpdateAppointmentCommand, Unit>
    {
        private readonly IAppointmentRepository _repository;
        private readonly ILogger<UpdateAppointmentHandler> _logger;
        public UpdateAppointmentHandler(IAppointmentRepository repository, ILogger<UpdateAppointmentHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Unit> Handle(UpdateAppointmentCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var appointment = new Appointment
                {
                    PersonalId = command.PersonalId,
                    FirstName = command.FirstName,
                    LastName = command.LastName,
                    AppointmentDate = command.AppointmentDate,
                    Notes = command.Notes
                };
                await _repository.UpdateAppointment(appointment); _logger.LogInformation("finish delete appointment for {PersonalId}: ", command.PersonalId);
                _logger.LogInformation("finish update appointment for {PersonalId}: ", command.PersonalId);
                return Unit.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error update appointment for {PersonalId}", command.PersonalId);
                throw new Exception();
            }
        }
    }

}
