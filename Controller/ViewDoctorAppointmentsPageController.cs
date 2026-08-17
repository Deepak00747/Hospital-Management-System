using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;

namespace Hospital_Management_System.Controller
{
    internal class ViewDoctorAppointmentsPageController
    {
        private IAppointmentRepository _appointmentRepository;
        private IPatientRepository _patientRepository;

        public ViewDoctorAppointmentsPageController(
            IAppointmentRepository appointmentRepository,
            IPatientRepository patientRepository)
        {
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
        }

        public Result<List<PrintableAppointment>> getDoctorAppointments(Doctor doctor)
        {
            Result<List<Appointment>> appointmentResult = _appointmentRepository.getAll();
            if (!appointmentResult.isSuccess)
                return Result<List<PrintableAppointment>>.withError(appointmentResult.ErrorMessage);

            Result<List<Patient>> patientResult = _patientRepository.getAll();
            if (!patientResult.isSuccess)
                return Result<List<PrintableAppointment>>.withError(patientResult.ErrorMessage);

            List<PrintableAppointment> appointmentsWithPatients = appointmentResult.Value!
                .Where(a => a.doctorId == doctor.doctorId)
                .Select(appointment =>
                {
                    Patient? patient = patientResult.Value!.FirstOrDefault(p => p.patientId == appointment.patientId);
                    return new PrintableAppointment(
                        $"{doctor.firstName} {doctor.lastName}",
                        patient != null ? $"{patient.firstName} {patient.lastName}" : "Unknown Patient",
                        appointment.description
                    );
                })
                .ToList();

            return Result<List<PrintableAppointment>>.withSuccess(appointmentsWithPatients);
        }
    }
}
