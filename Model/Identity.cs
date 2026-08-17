using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Management_System.Model
{
    internal sealed class Identity 
    {
        public string id { get; set; }
        public string password { get; set; }
        public Identity(string id, string password) { this.id = id; this.password = password; }
    }
}
