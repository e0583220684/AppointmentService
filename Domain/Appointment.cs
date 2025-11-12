using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;

namespace AppointmentService.Api.Models
{
    public class Appointment
    {
        [BsonId]
        public ObjectId AppointmentId { get; set; } = ObjectId.GenerateNewId();
        public long PersonalId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Notes { get; set; }

    }
}
