using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using AppointmentService.Api.Models;
using AppointmentService.Api.DTO; // <-- כאן ה‑DTO
using MediatR;
using AppointmentService.Api.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using System.Linq;
using System;

namespace AppointmentService.Api.Queries
{
    public class GetAllAppointmentsHandler : IRequestHandler<GetAllAppointmentsQuery, IEnumerable<AppointmentDTO>>
    {
        private readonly IAppointmentRepository _repository;
        private readonly ILogger<GetAllAppointmentsHandler> _logger;

        public GetAllAppointmentsHandler(IAppointmentRepository repository, ILogger<GetAllAppointmentsHandler> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<AppointmentDTO>> Handle(GetAllAppointmentsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Start GetAllAppointments");

                IEnumerable<Appointment> appointments = await _repository.GetAllAppointment();

                // המרה ל-DTO
                var appointmentsDto = appointments.Select(AppointmentDTO.FromEntity);

                _logger.LogInformation("Finish GetAllAppointments");

                return appointmentsDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error GetAllAppointments");
                throw;
            }
        }
    }
}
