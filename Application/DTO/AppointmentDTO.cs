using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using System;
using System.Collections.Generic;
using AppointmentService.Api.Models;

namespace AppointmentService.Api.DTO
{
    public class AppointmentDTO
    {
        public ObjectId AppointmentId { get; set; }
        public long PersonalId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Notes { get; set; }

        // המרה מ-Entity ל-DTO בתוך המחלקה
        public static AppointmentDTO FromEntity(Appointment appointment)
        {
            return new AppointmentDTO
            {
                PersonalId = appointment.PersonalId,
                FirstName = appointment.FirstName,
                LastName = appointment.LastName,
                AppointmentDate = appointment.AppointmentDate,
                Notes = appointment.Notes
            };
        }
    }
}
