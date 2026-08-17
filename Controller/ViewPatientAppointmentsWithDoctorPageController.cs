using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;

namespace Hospital_Management_System.Controller
{
    internal class ViewPatientAppointmentsWithDoctorPageController
    {
        private IPatientRepository _patientRepository;
        private IAppointmentRepository _appointmentRepository;

        public ViewPatientAppointmentsWithDoctorPageController(
            IPatientRepository patientRepository,
            IAppointmentRepository appointmentRepository)
        {
            _patientRepository = patientRepository;
            _appointmentRepository = appointmentRepository;
        }

        public Result<Patient> getPatientById(string patientId)
        {
            try
            {
                Result<List<Patient>> patientListResult = _patientRepository.getAll();
                if (!patientListResult.isSuccess)
                    return Result<Patient>.withError(patientListResult.ErrorMessage);

                List<Patient>? patientList = patientListResult.Value;
                if (patientList == null)
                    return Result<Patient>.withError("Patient data is empty!");

                Patient? patient = patientList.FirstOrDefault(p => p.patientId == patientId);

                if (patient == null)
                    return Result<Patient>.withError($"No patient found with ID: {patientId}");

                return Result<Patient>.withSuccess(patient);
            }
            catch (Exception ex)
            {
                return Result<Patient>.withError($"Error retrieving patient: {ex.Message}");
            }
        }

        public Result<List<PrintableAppointment>> getAppointmentsBetweenPatientAndDoctor(string patientId, Doctor loggedInDoctor)
        {
            try
            {
                Result<List<Appointment>> appointmentResult = _appointmentRepository.getAll();
                if (!appointmentResult.isSuccess)
                    return Result<List<PrintableAppointment>>.withError(appointmentResult.ErrorMessage);

                List<Appointment>? appointmentList = appointmentResult.Value;
                if (appointmentList == null)
                    return Result<List<PrintableAppointment>>.withError("Appointment data is empty!");

                List<PrintableAppointment> filteredAppointments = appointmentList
                    .Where(a => a.patientId == patientId && a.doctorId == loggedInDoctor.doctorId)
                    .Select(appointment => new PrintableAppointment(
                        $"{loggedInDoctor.firstName} {loggedInDoctor.lastName}",
                        "Patient", 
                        appointment.description
                    ))
                    .ToList();

                return Result<List<PrintableAppointment>>.withSuccess(filteredAppointments);
            }
            catch (Exception ex)
            {
                return Result<List<PrintableAppointment>>.withError($"Error retrieving appointments: {ex.Message}");
            }
        }
    }
}
