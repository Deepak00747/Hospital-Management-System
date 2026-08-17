using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;

namespace Hospital_Management_System.Controller
{
    internal class BookAppointmentPageController
    {
        private IAppointmentRepository _appointmentRepository;
        private IPatientRepository _patientRepository;
        public BookAppointmentPageController(IPatientRepository patientRepository,IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
        }

        public Result<bool> AddAppointment(Patient targetPatient, Appointment appointment)
        {
            try{

                Result<List<Patient>> patientResult = _patientRepository.getAll();

                if (!patientResult.isSuccess)
                {
                    return Result<bool>.withError($"Failed to retrieve patient: {patientResult.ErrorMessage}");
                }

                List<Patient> patientList = patientResult.Value!;

                int patientIndex = patientList.FindIndex( p => p.patientId == targetPatient.patientId);

                targetPatient = patientList[patientIndex];

                //AnsiConsole.WriteLine(targetPatient.doctorId + appointment.doctorId);

                if (targetPatient.doctorId != null && targetPatient.doctorId.Equals(appointment.doctorId))
                {
                    return Result<bool>.withError("Upcoming appointment with this doctor already exists for the patient");
                }

                targetPatient.doctorId = appointment.doctorId;

                patientList[patientIndex] = targetPatient;

                Result<List<Appointment>> existingAppointmentsResult = _appointmentRepository.getAll();

                Result<bool> patientInsertResult = _patientRepository.insertAll(patientList);

                if (!patientInsertResult.isSuccess)
                {
                    return Result<bool>.withError($"Failed to save patient: {patientInsertResult.ErrorMessage}");
                }

                if (!existingAppointmentsResult.isSuccess)
                {
                    return Result<bool>.withError($"Failed to retrieve existing appointments: {existingAppointmentsResult.ErrorMessage}");
                }

                List<Appointment> appointmentList = existingAppointmentsResult.Value ?? new List<Appointment>();

                appointmentList.Add(appointment);

                Result<bool> insertResult = _appointmentRepository.insertAll(appointmentList);

                if (!insertResult.isSuccess)
                {
                    return Result<bool>.withError($"Failed to save appointment: {insertResult.ErrorMessage}");
                }

                return Result<bool>.withSuccess(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.withError($"Unexpected error while adding appointment: {ex.Message}");
            }
        }
    }
}
