using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Management_System.Model
{
    internal class Appointment
    {
        public string patientId { get; set; }
        public string doctorId { get; set; }
        public string description { get; set; }

        public Appointment(string patientId, string doctorId, string description)
        {
            this.patientId = patientId;
            this.doctorId = doctorId;
            this.description = description;
        }
    }
}
