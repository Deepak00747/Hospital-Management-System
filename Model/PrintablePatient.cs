using Hospital_Management_System.Data;

namespace Hospital_Management_System.Model
{
    internal sealed class PrintablePatient
    {
        public  string patientName {  get; set; }
        public  string doctorName {  get; set; }
        public  string email { get; set; }
        public  string phone { get;  set; }
        public  Address address { get; set; }
        public PrintablePatient(string patientName, string doctorName, string email, string phone, Address address)
        {
            this.patientName = patientName;
            this.doctorName = doctorName;
            this.email = email;
            this.phone = phone;
            this.address = address;
        }
    }
}
