using Hospital_Management_System.Model;
using Hospital_Management_System.Utility;

namespace Hospital_Management_System.Repository
{
    internal class AppointmentRepository : IAppointmentRepository
    {
        ICsvHandler csvHandler;

        public AppointmentRepository(ICsvHandler csvHandler)
        {
            this.csvHandler = csvHandler;
        }

        public Result<List<Appointment>> getAll()
        {
            Result<string> appointmentPathResult = SettingsExtractor.instance.appointmentPath;
            if (!appointmentPathResult.isSuccess && appointmentPathResult.Value == null)
                return Result<List<Appointment>>.withError("There was a problem fetching appointmentPath from appSettings");

            string appointmentPath = appointmentPathResult.Value!;
            return csvHandler.ReadCSV<Appointment>(appointmentPath);
        }

        public Result<bool> insertAll(List<Appointment> appointments)
        {
            Result<string> appointmentPathResult = SettingsExtractor.instance.appointmentPath;
            if (!appointmentPathResult.isSuccess && appointmentPathResult.Value == null)
                return Result<bool>.withError("There was a problem fetching appointmentPath from appSettings");

            string appointmentPath = appointmentPathResult.Value!;
            return csvHandler.WriteCSV(appointmentPath, appointments);
        }
    }
}
