using System.Threading.Tasks;
using System.Threading;
using MediatR;
using System;
using AppointmentService.Api.Infrastructure.Repositories;
using MongoDB.Driver;
using Microsoft.Extensions.Logging;

namespace AppointmentService.Api.Application.Commands.DeleteAppointment
{
    public class DeleteAppointmentHandler : IRequestHandler<DeleteAppointmentCommand, Unit>
    {
        private readonly IAppointmentRepository _repository;
        private readonly ILogger<DeleteAppointmentHandler> _logger;
        public DeleteAppointmentHandler(IAppointmentRepository repository, ILogger<DeleteAppointmentHandler> logger) {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Unit> Handle(DeleteAppointmentCommand command, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("start delete appointment for {PersonalId}: ", command.PersonalId);
                await _repository.DeleteAppointment(command.PersonalId);
                _logger.LogInformation("finish delete appointment for {PersonalId}: ", command.PersonalId);
                return Unit.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error delete appointment for {PersonalId}", command.PersonalId);
                throw new Exception();
            }
        } 
    }
}
