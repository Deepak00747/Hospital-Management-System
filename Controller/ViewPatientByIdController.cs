using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;

namespace Hospital_Management_System.Controller
{
    internal class ViewPatientByIdPageController
    {
        private IPatientRepository _patientRepository;
        private IDoctorRepository _doctorRepository;

        public ViewPatientByIdPageController(IPatientRepository patientRepository, IDoctorRepository doctorRepository)
        {
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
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

                // Find patient by ID using LINQ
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

        public Result<Doctor> getDoctorById(string doctorId)
        {
            try
            {
                Result<List<Doctor>> doctorListResult = _doctorRepository.getAll();
                if (!doctorListResult.isSuccess)
                    return Result<Doctor>.withError(doctorListResult.ErrorMessage);

                List<Doctor>? doctorList = doctorListResult.Value;
                if (doctorList == null)
                    return Result<Doctor>.withError("Doctor data is empty!");

                Doctor? doctor = doctorList.FirstOrDefault(d => d.doctorId == doctorId);

                if (doctor == null)
                    return Result<Doctor>.withError($"No doctor found with ID: {doctorId}");

                return Result<Doctor>.withSuccess(doctor);
            }
            catch (Exception ex)
            {
                return Result<Doctor>.withError($"Error retrieving doctor: {ex.Message}");
            }
        }
    }
}
