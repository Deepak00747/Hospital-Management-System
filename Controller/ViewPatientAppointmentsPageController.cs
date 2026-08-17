using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;

namespace Hospital_Management_System.Controller
{
    internal class ViewPatientAppointmentsPageController
    {
        private IAppointmentRepository _appointmentRepository;
        private IDoctorRepository _doctorRepository;

        public ViewPatientAppointmentsPageController(
            IAppointmentRepository appointmentRepository,
            IDoctorRepository doctorRepository)
        {
            _appointmentRepository = appointmentRepository;
            _doctorRepository = doctorRepository;
        }

        public Result<List<PrintableAppointment>> getPatientAppointments(Patient patient)
        {
            Result<List<Appointment>> appointmentResult = _appointmentRepository.getAll();
            if (!appointmentResult.isSuccess)
                return Result<List<PrintableAppointment>>.withError(appointmentResult.ErrorMessage);

            Result<List<Doctor>> doctorResult = _doctorRepository.getAll();
            if (!doctorResult.isSuccess)
                return Result<List<PrintableAppointment>>.withError(doctorResult.ErrorMessage);

            List<PrintableAppointment> appointmentsWithDoctors = appointmentResult.Value!
                .Where(a => a.patientId == patient.patientId)
                .Select(appointment =>
                {
                    Doctor? doctor = doctorResult.Value!.FirstOrDefault(d => d.doctorId == appointment.doctorId);

                    return new PrintableAppointment(
                        doctor != null ? $"{doctor.firstName} {doctor.lastName}" : "Unknown Doctor",
                        $"{patient.firstName} {patient.lastName}",
                        appointment.description
                        );

                })
                .ToList();

            return Result<List<PrintableAppointment>>.withSuccess(appointmentsWithDoctors);
        }
    }

}
