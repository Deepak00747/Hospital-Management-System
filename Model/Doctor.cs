using Hospital_Management_System.Data;


namespace Hospital_Management_System.Model
{
    internal class Doctor
    {
        public string doctorId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string password { get; set; }
        public Address address { get; set; }

        public Doctor(string doctorId, string firstName, string lastName, string email, string phone, string password, Address address)

        {
            this.doctorId = doctorId;
            this.firstName = firstName;
            this.lastName = lastName;
            this.password = password;
            this.email = email;
            this.phone = phone;
            this.address = address;
        }

        public override string ToString()
        {
            return $"Dr. {firstName} {lastName} | {email} | {phone} | {address}";
        }

    }
}
