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
    public class AuthService
    {
        private readonly string _patientsPath;
        private readonly string _doctorsPath;
        private readonly string _adminsPath;

        public AuthService(string dataDir)
        {
            _patientsPath = Path.Combine(dataDir, "patients.txt");
            _doctorsPath = Path.Combine(dataDir, "doctors.txt");
            _adminsPath = Path.Combine(dataDir, "admins.txt");
        }

        public User? Login(int id, string password)
        {
            if (TryFindInPatients(id, password, out var p)) return p!;
            if (TryFindInDoctors(id, password, out var d)) return d!;
            if (TryFindInAdmins(id, password, out var a)) return a!;
            return null;
        }

        public bool TryFindInPatients(int id, string pw, out Patient? patient)
            => TryFind(_patientsPath, ParsePatient, id, pw, out patient);

        public bool TryFindInDoctors(int id, string pw, out Doctor? doctor)
            => TryFind(_doctorsPath, ParseDoctor, id, pw, out doctor);

        public bool TryFindInAdmins(int id, string pw, out Admin? admin)
            => TryFind(_adminsPath, ParseAdmin, id, pw, out admin);

        private static bool TryFind<TUser>(string path, Func<string, TUser?> parser,
            int id, string pw, out TUser? found) where TUser : User
        {
            found = default;
            foreach (var line in FileManager.ReadLines(path))
            {
                var obj = parser(line);
                if (obj is null) continue;
                if (obj.Id == id && obj.Password == pw)
                {
                    found = obj;
                    return true;
                }
            }
            return false;
        }

        private static Patient? ParsePatient(string line)
        {
            // Id|FirstName|LastName|Email|Password|Phone|StreetNo|Street|City|State|MyDoctorId
            var p = line.Split('|');
            if (p.Length < 11) return null;
            return new Patient
            {
                Id = int.Parse(p[0]),
                FirstName = p[1],
                LastName = p[2],
                Email = p[3],
                Password = p[4],
                Phone = p[5],
                StreetNo = p[6],
                Street = p[7],
                City = p[8],
                State = p[9],
                MyDoctorId = int.TryParse(p[10], out var md) ? md : null
            };
        }

        private static Doctor? ParseDoctor(string line)
        {
            // Id|FirstName|LastName|Email|Password|Phone|StreetNo|Street|City|State
            var p = line.Split('|');
            if (p.Length < 10) return null;
            return new Doctor
            {
                Id = int.Parse(p[0]),
                FirstName = p[1],
                LastName = p[2],
                Email = p[3],
                Password = p[4],
                Phone = p[5],
                StreetNo = p[6],
                Street = p[7],
                City = p[8],
                State = p[9],
            };
        }

        private static Admin? ParseAdmin(string line)
        {
            // Id|FirstName|LastName|Email|Password
            var p = line.Split('|');
            if (p.Length < 5) return null;
            return new Admin
            {
                Id = int.Parse(p[0]),
                FirstName = p[1],
                LastName = p[2],
                Email = p[3],
                Password = p[4]
            };
        }
    }
}
