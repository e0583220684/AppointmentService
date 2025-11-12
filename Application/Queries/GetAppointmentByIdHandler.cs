using System.Threading.Tasks;
using System.Threading;
using AppointmentService.Api.Models;
using AppointmentService.Api.DTO; // <-- כאן ה‑DTO
using MediatR;
using AppointmentService.Api.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using System;

namespace AppointmentService.Api.Queries
{
    public class GetAppointmentByIdHandler : IRequestHandler<GetAppointmentByIdQuery, AppointmentDTO>
    {
        private readonly IAppointmentRepository _repository;
        private readonly ILogger<GetAppointmentByIdHandler> _logger;

        public GetAppointmentByIdHandler(IAppointmentRepository repository, ILogger<GetAppointmentByIdHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<AppointmentDTO> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Start GetAppointmentById");

                Appointment appointment = await _repository.GetAppointmentById(request.PersonalId);

                var appointmentDto = AppointmentDTO.FromEntity(appointment);

                _logger.LogInformation("Finish GetAppointmentById");

                return appointmentDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error GetAppointmentById");
                throw;
            }
        }
    }
}
