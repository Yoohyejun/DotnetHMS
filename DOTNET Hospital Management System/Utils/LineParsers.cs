using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Utils
{
    public static class LineParsers
    {
        private static string Clean(string s)
            => (s ?? "").Trim().TrimStart('\uFEFF');
        
        // patients.txt : Id|FirstName|LastName|Email|Password|Phone|StreetNo|Street|City|State|MyDoctorId
        public static Patient? ParsePatient(string line)
        {
            var p = line.Split('|');
            if (p.Length < 11) return null;
            if (!int.TryParse(p[0], out var id)) return null;
            int? myDoctorId = null;
            if (int.TryParse(p[10], out var md)) myDoctorId = md;

            return new Patient
            {
                Id = id,
                FirstName = p[1],
                LastName = p[2],
                Email = p[3],
                Password = p[4],
                Phone = p[5],
                StreetNo = p[6],
                Street = p[7],
                City = p[8],
                State = p[9],
                MyDoctorId = myDoctorId
            };
        }

        // doctors.txt : Id|FirstName|LastName|Email|Password|Phone|StreetNo|Street|City|State
        public static Doctor? ParseDoctor(string line)
        {

            if (string.IsNullOrWhiteSpace(line)) return null;
            var p = line.Split('|');
            if (p.Length < 10) return null;
            static string Clean(string s) => (s ?? "").Trim().TrimStart('\uFEFF');

            if (!int.TryParse(Clean(p[0]), out var id)) return null;
            return new Doctor
            {
                Id = id,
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

        // admins.txt : Id|FirstName|LastName|Email|Password
        public static Admin? ParseAdmin(string line)
        {

            if (string.IsNullOrWhiteSpace(line)) return null;
            var p = line.Split('|');
            if (p.Length < 5) return null;
            static string Clean(string s) => (s ?? "").Trim().TrimStart('\uFEFF');

            if (!int.TryParse(Clean(p[0]), out var id)) return null;
            return new Admin
            {
                Id = id,
                FirstName = p[1],
                LastName = p[2],
                Email = p[3],
                Password = p[4],
            };
        }

        public static Appointment? ParseAppointment(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;

            var p = line.Split('|');
            if (p.Length != 6) return null;

            if (!int.TryParse(Clean(p[0]), out var apptId)) return null;
            if (!int.TryParse(Clean(p[1]), out var did)) return null;
            var dname = Clean(p[2]);
            if (!int.TryParse(Clean(p[3]), out var pid)) return null;
            var pname = Clean(p[4]);
            var notes = Clean(p[5]);

            return new Appointment
            {
                AppointmentId = apptId,
                DoctorId = did,
                DoctorName = dname,
                PatientId = pid,
                PatientName = pname,
                Notes = notes
            };
        }
    }
}
