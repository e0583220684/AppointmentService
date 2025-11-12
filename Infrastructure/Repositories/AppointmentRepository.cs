using System.Collections.Generic;
using System.Threading.Tasks;
using AppointmentService.Api.Models;
using MongoDB.Driver;

namespace AppointmentService.Api.Infrastructure.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {

        private readonly IMongoCollection<Appointment> _collection;

        public AppointmentRepository(IMongoDatabase database)
        {
            _collection = database.GetCollection<Appointment>("Appointments");
        }

        public async Task CreateAppointment(Appointment appointment)
        {
            await _collection.InsertOneAsync(appointment);
        }
        public async Task UpdateAppointment(Appointment appointment)
        {
            await _collection.ReplaceOneAsync(a => a.PersonalId == appointment.PersonalId, appointment);

        }
        public async Task DeleteAppointment(long id)
        {
            await _collection.DeleteOneAsync(a => a.PersonalId == id);
        }
        public async Task<Appointment> GetAppointmentById(long id)
        {
            return await _collection.Find(a => a.PersonalId == id).FirstOrDefaultAsync();
        }
        public async Task<List<Appointment>> GetAllAppointment()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }
    }
}
