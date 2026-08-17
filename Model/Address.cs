using Hospital_Management_System.Model;

namespace Hospital_Management_System.Model
{
    internal sealed class Address 
    {
        public string streetNo {  get; set; }
        public string streetName  { get; set; }
        public string city { get; set; }  
        public string state { get; set; }
        public Address(string streetNo, string streetName, string city, string state)
        {
            this.streetNo = streetNo;
            this.streetName = streetName;
            this.city = city;
            this.state = state;
        }

        // #Override
        public override string ToString()
        {
            return $"{streetNo} {streetName}, {city}, {state}";
        }
    }
}
