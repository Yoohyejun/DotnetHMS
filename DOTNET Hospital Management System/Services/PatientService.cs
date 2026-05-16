using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;
using HospitalManagementSystem.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem.Services
{
    public class PatientService
    {
        private readonly string _patientsPath;
        private readonly string _appointmentsPath;
        private readonly string _doctorsPath;

        public PatientService(string dataDir)
        {
            _patientsPath = Path.Combine(dataDir, "patients.txt");
            _appointmentsPath = Path.Combine(dataDir, "appointments.txt");
            _doctorsPath = Path.Combine(dataDir, "doctors.txt");
        }

        public Patient GetMyDetails(int patientId) => LoadPatients().First(p => p.Id == patientId);

        public Doctor? GetMyDoctor(int patientId)
        {
            var me = LoadPatients().FirstOrDefault(p => p.Id == patientId);
            if (me?.MyDoctorId is null) return null;
            return LoadDoctors().FirstOrDefault(d => d.Id == me.MyDoctorId.Value);
        }
        public Doctor? EnsureMyDoctorInteractive(int patientId)
        {
            var existing = GetMyDoctor(patientId);
            if (existing != null) return existing;

            Console.WriteLine("You are not registered to a doctor yet.");
            Console.WriteLine("--- Select your doctor ---");

            var doctors = LoadDoctors().OrderBy(d => d.FullName).ToList();
            if (doctors.Count == 0)
            {
                Console.WriteLine("No doctors available.");
                return null;
            }

            for (int i = 0; i < doctors.Count; i++)
            {
                var d = doctors[i];
                Console.WriteLine($"{i + 1})");
                Console.WriteLine($"{d.FullName}\n{d.Email}\n{(string.IsNullOrWhiteSpace(d.Phone) ? "-" : d.Phone)}");
                Console.WriteLine();
            }

            Console.Write($"Enter number (1-{doctors.Count}): ");
            if (!int.TryParse(Console.ReadLine(), out var pick) || pick < 1 || pick > doctors.Count)
            {
                Console.WriteLine("Invalid selection.");
                return null;
            }

            var chosen = doctors[pick - 1];

            var registered = RegisterDoctor(patientId, chosen.Id);
            if (registered is null)
            {
                Console.WriteLine("Doctor not found or failed to register.");
                return null;
            }

            Console.WriteLine($"Registered to Dr. {registered.FullName}.");
            return registered;
        }

        public Doctor? RegisterDoctor(int patientId, int doctorId)
        {
            var doctor = LoadDoctors().FirstOrDefault(d => d.Id == doctorId);
            if (doctor is null) return null;

            var patients = LoadPatients().ToList();
            var me = patients.FirstOrDefault(p => p.Id == patientId);
            if (me is null) return null;

            me.MyDoctorId = doctorId;

            var lines = patients.Select(FormatPatientLine);
            FileManager.WriteAll(_patientsPath, lines);
            return doctor;
        }

        public IEnumerable<Appointment> GetMyAppointments(int patientId)
            => LoadAppointments().Where(a => a.PatientId == patientId);

        public Appointment? BookAppointmentInteractive(int patientId)
        {
            var myDoc = EnsureMyDoctorInteractive(patientId);
            if (myDoc is null)
            {
                Console.WriteLine("Registration cancelled or failed.");
                return null;
            }

            Console.Write("Notes (optional): ");
            var notes = Console.ReadLine();

            var appt = BookAppointment(patientId, myDoc.Id, notes);

            Console.WriteLine($"Booked: {appt}");
            return appt;
        }

        public Appointment BookAppointment(int patientId, int doctorId, string? notes)
        {
            var patients = LoadPatients().ToList();
            var me = patients.FirstOrDefault(p => p.Id == patientId)
                     ?? throw new InvalidOperationException("Patient not found.");

            int effectiveDoctorId;
            string doctorName;

            if (me.MyDoctorId is int assigned)
            {
                var doc = LoadDoctors().FirstOrDefault(d => d.Id == assigned)
                          ?? throw new InvalidOperationException("Doctor not found.");

                effectiveDoctorId = doc.Id;
                doctorName = doc.FullName;
            }
            else
            {
                var doc = LoadDoctors().FirstOrDefault(d => d.Id == doctorId)
                          ?? throw new InvalidOperationException("Doctor not found.");

                me.MyDoctorId = doc.Id;
                effectiveDoctorId = doc.Id;
                doctorName = doc.FullName;

                var lines = patients.Select(FormatPatientLine);
                FileManager.WriteAll(_patientsPath, lines);
            }

            var appt = new Appointment
            {
                AppointmentId = IdGenerator.NewAppointmentId(LoadAppointmentIds()),
                PatientId = patientId,
                PatientName = me.FullName,
                DoctorId = effectiveDoctorId,
                DoctorName = doctorName, 
                Notes = notes
            };

            var safeNotes = (appt.Notes ?? "").Replace("|", "/");

            FileManager.AppendLine(_appointmentsPath,
            $"{appt.AppointmentId}|{appt.DoctorId}|{appt.DoctorName}|{appt.PatientId}|{appt.PatientName}|{safeNotes}");


            return appt;
        }

        private static string FormatPatientLine(Patient p)
            => $"{p.Id}|{p.FirstName}|{p.LastName}|{p.Email}|{p.Password}|{p.Phone}|{p.StreetNo}|{p.Street}|{p.City}|{p.State}|{p.MyDoctorId}";

        private IEnumerable<Patient> LoadPatients()
            => FileManager.ReadLines(_patientsPath).Select(LineParsers.ParsePatient).OfType<Patient>();

        private IEnumerable<Doctor> LoadDoctors()
            => FileManager.ReadLines(_doctorsPath).Select(LineParsers.ParseDoctor).OfType<Doctor>();

        private IEnumerable<Appointment> LoadAppointments()
            => FileManager.ReadLines(_appointmentsPath).Select(LineParsers.ParseAppointment).OfType<Appointment>();

        private HashSet<int> LoadAppointmentIds()
            => LoadAppointments().Select(a => a.AppointmentId).ToHashSet();
    }
}
