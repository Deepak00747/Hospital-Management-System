
namespace Hospital_Management_System.Model
{
    internal sealed class Patient
    {
        public string patientId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string? doctorId { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string phone { get; set; }
        public Address address { get; set; }
        public Patient(string patientId, string firstName, string lastName,string? doctorId, string email, string phone, string password, Address address)        {
            this.patientId = patientId;
            this.firstName = firstName;
            this.lastName = lastName;
            this.doctorId = doctorId;
            this.password = password;
            this.email = email;
            this.phone = phone;
            this.address = address;
        }

    }
}
