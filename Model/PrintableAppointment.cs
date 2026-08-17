using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Management_System.Model
{
    internal class PrintableAppointment
    {
        public string doctorName;
        public string patientName;
        public string description;
        public PrintableAppointment(string doctorName, string patientName, string description)
        {
            this.doctorName = doctorName;
            this.patientName = patientName;
            this.description = description;
        }   

    }
}
