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
    public class AdminService
    {
        private readonly string _patientsPath;
        private readonly string _doctorsPath;
        private readonly string _adminsPath;

        public AdminService(string dataDir)
        {
            _patientsPath = Path.Combine(dataDir, "patients.txt");
            _doctorsPath = Path.Combine(dataDir, "doctors.txt");
            _adminsPath = Path.Combine(dataDir, "admins.txt");
        }

        public IEnumerable<Patient> ListAllPatients() => LoadPatients();
        public IEnumerable<Doctor> ListAllDoctors() => LoadDoctors();

        public Patient? GetPatientDetails(int patientId)
            => LoadPatients().FirstOrDefault(p => p.Id == patientId);
        public Doctor? GetDoctorDetails(int doctorId)
            => LoadDoctors().FirstOrDefault(d => d.Id == doctorId);

        private HashSet<int> LoadAllUserIds()
        {
            var ids = new HashSet<int>();
            foreach (var p in LoadPatients()) ids.Add(p.Id);
            foreach (var d in LoadDoctors()) ids.Add(d.Id);
            foreach (var a in LoadAdmins()) ids.Add(a.Id);
            return ids;
        }

        public Patient AddPatient(Patient p)
        {
            if (p.Id == 0) p.Id = HospitalManagementSystem.Utils.IdGenerator.NewUserId(LoadAllUserIds());
            FileManager.AppendLine(_patientsPath,
                $"{p.Id}|{p.FirstName}|{p.LastName}|{p.Email}|{p.Password}|{p.Phone}|{p.StreetNo}|{p.Street}|{p.City}|{p.State}|{p.MyDoctorId}");
            return p;
        }

        public Doctor AddDoctor(Doctor d)
        {
            if (d.Id == 0) d.Id = HospitalManagementSystem.Utils.IdGenerator.NewUserId(LoadAllUserIds());
            FileManager.AppendLine(_doctorsPath,
                $"{d.Id}|{d.FirstName}|{d.LastName}|{d.Email}|{d.Password}|{d.Phone}|{d.StreetNo}|{d.Street}|{d.City}|{d.State}");
            return d;
        }

        

        private IEnumerable<Patient> LoadPatients()
            => FileManager.ReadLines(_patientsPath).Select(LineParsers.ParsePatient).OfType<Patient>();

        private IEnumerable<Doctor> LoadDoctors()
            => FileManager.ReadLines(_doctorsPath).Select(LineParsers.ParseDoctor).OfType<Doctor>();

        private IEnumerable<Admin> LoadAdmins()
            => FileManager.ReadLines(_adminsPath).Select(LineParsers.ParseAdmin).OfType<Admin>();
    }
}
