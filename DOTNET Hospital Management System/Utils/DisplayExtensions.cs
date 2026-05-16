using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Utils
{
    public static class DisplayExtensions
    {
        public static string ToDisplaySummary(this Doctor d)
            => $"ID : {d.Id}\nFull Name : {d.FullName}\nEmail : {d.Email}\nPhone : {(string.IsNullOrWhiteSpace(d.Phone) ? "-" : d.Phone)}";

        public static string ToDisplaySummary(this Patient p)
        {
            var street = string.Join(" ", new[] { p.StreetNo, p.Street }.Where(s => !string.IsNullOrWhiteSpace(s)));
            var address = string.Join(", ", new[] { street, p.City, p.State }.Where(s => !string.IsNullOrWhiteSpace(s)));
            var phone = string.IsNullOrWhiteSpace(p.Phone) ? "-" : p.Phone;
            return $"ID : {p.Id}\nFull Name : {p.FullName}\nEmail : {p.Email}\nPhone : {phone}\nAddress : {address}";
        }
    }
}
