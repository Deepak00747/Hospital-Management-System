using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Management_System.Model
{
    internal class Admin
    {
        public required string adminId { get; set; }
        public required string firstName { get; set; }
        public required string lastName { get; set; }
        public required string password { get; set; }
        public Admin(string adminId, string firstName, string lastName, string password)
        {
            this.adminId = adminId;
            this.firstName = firstName;
            this.lastName = lastName;
            this.password = password;
        }   
    }
}
