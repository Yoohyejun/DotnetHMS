using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace HospitalManagementSystem.Models
{
    public class Appointment
    {
        public int AppointmentId { get; init; }
        public int DoctorId { get; init; }
        public string DoctorName { get; set; } = "";
        public int PatientId { get; init; }
        public string PatientName { get; set; } = "";
        public string? Notes { get; set; }

        public override string ToString()
        {
            string nameP = string.IsNullOrWhiteSpace(PatientName) ? $"#{PatientId}" : PatientName;
            string nameD = string.IsNullOrWhiteSpace(DoctorName) ? $"#{DoctorId}" : DoctorName;
            string note = string.IsNullOrWhiteSpace(Notes) ? "-" : Notes!.Replace("\r", " ").Replace("\n", " ");
            return $"Patient : {nameP} | Doctor : {nameD} | Notes : {note}";
        }
    }
}
