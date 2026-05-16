using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace HospitalManagementSystem.Models
{
    public abstract class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public virtual string FullName => $"{FirstName} {LastName}";
        public virtual string Address => string.Empty;

        public override string ToString() => $"#{Id} - {FullName} ({Email})";



    }

}
