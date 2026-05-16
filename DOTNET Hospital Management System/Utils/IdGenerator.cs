using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Linq;
namespace HospitalManagementSystem.Utils
{
    public static class IdGenerator
    {
        public static int NewUserId() => RandomNumberGenerator.GetInt32(10_000, 10_000_000);
        public static int NewAppointmentId() => RandomNumberGenerator.GetInt32(10_000, 10_000_000);

        public static int NewUserId(HashSet<int> existing)
            => NewUniqueInt(existing);

        public static int NewAppointmentId(HashSet<int> existing)
            => NewUniqueInt(existing);

        private static int NewUniqueInt(HashSet<int> existing)
        {
            while (true)
            {
                int id = RandomNumberGenerator.GetInt32(10_000, 10_000_000);
                if (!existing.Contains(id)) return id;
            }
        }
    }
}
