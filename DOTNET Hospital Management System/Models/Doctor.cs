using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace HospitalManagementSystem.Models
{
    public class Doctor : User
    {
        public string? Phone { get; set; }
        public string? StreetNo { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }

        public override string Address
        {
            get
            {
                var street = string.Join(" ",
                    new[] { StreetNo, Street }.Where(s => !string.IsNullOrWhiteSpace(s)));
                return string.Join(", ",
                    new[] { street, City, State }.Where(s => !string.IsNullOrWhiteSpace(s)));
            }
        }

        public override string ToString() =>
            $"""
            ID : {Id}
            Full Name : {FullName}
            Email : {Email}
            Phone : {(string.IsNullOrWhiteSpace(Phone) ? "-" : Phone)}
            Address {Address}
            """;
        
        public string ToSummaryString() =>
            $"""
            Full Name : {FullName}
            Email : {Email}
            Phone : {(string.IsNullOrWhiteSpace(Phone) ? "-" : Phone)}
            """;
    }
}
