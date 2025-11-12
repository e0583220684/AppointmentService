using AppointmentService.Api.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppointmentService.Api.Infrastructure.Repositories
{
    public interface IAppointmentRepository
    {
        Task CreateAppointment(Appointment appointment);
        Task UpdateAppointment(Appointment appointment);
        Task DeleteAppointment(long id);
        Task<Appointment> GetAppointmentById(long id);
        Task<List<Appointment>> GetAllAppointment();
       
    }
}
