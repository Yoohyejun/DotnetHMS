using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace HospitalManagementSystem.Models
{
    public class Admin : User
    {
        public override string ToString() =>
            $@"Full Name : {FullName}
            Email : {Email}";
    }
}
