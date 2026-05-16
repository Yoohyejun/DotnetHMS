using HospitalManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using HospitalManagementSystem.Utils;

namespace HospitalManagementSystem.Services
{
    public class DoctorService
    {
        private readonly string _doctorsPath;
        private readonly string _patientsPath;
        private readonly string _appointmentsPath;

        public DoctorService(string dataDir)
        {
            _doctorsPath = Path.Combine(dataDir, "doctors.txt");
            _patientsPath = Path.Combine(dataDir, "patients.txt");
            _appointmentsPath = Path.Combine(dataDir, "appointments.txt");
        }

        public Doctor GetMyDetails(int doctorId)
            => LoadDoctors().First(d => d.Id == doctorId);

        public IEnumerable<Patient> GetMyPatients(int doctorId)
            => LoadPatients().Where(p => p.MyDoctorId == doctorId);

        public IEnumerable<Appointment> GetAllMyAppointments(int doctorId)
            => LoadAppointments().Where(a => a.DoctorId == doctorId);

        public Patient? CheckPatient(int doctorId, int patientId)
            => LoadPatients().FirstOrDefault(p => p.Id == patientId);

        private IEnumerable<Doctor> LoadDoctors()
            => FileManager.ReadLines(_doctorsPath).Select(LineParsers.ParseDoctor).OfType<Doctor>();

        private IEnumerable<Patient> LoadPatients()
            => FileManager.ReadLines(_patientsPath).Select(LineParsers.ParsePatient).OfType<Patient>();

        private IEnumerable<Appointment> LoadAppointments()
            => FileManager.ReadLines(_appointmentsPath).Select(LineParsers.ParseAppointment).OfType<Appointment>();
    }
}
