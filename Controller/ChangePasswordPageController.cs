using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;

namespace Hospital_Management_System.Controller
{
    internal class ChangePasswordPageController
    {
        private IAdminRepository _adminRepository;
        private IDoctorRepository _doctorRepository;
        private IPatientRepository _patientRepository;

        public ChangePasswordPageController(
            IAdminRepository adminRepository,
            IDoctorRepository doctorRepository,
            IPatientRepository patientRepository)
        {
            _adminRepository = adminRepository;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
        }

        public Result<bool> changePassword(object userObject, string newPassword)
        {
            try
            {
                switch (userObject)
                {
                    case Doctor doctor:
                        return changePassword(doctor, newPassword);
                    case Patient patient:
                        return changePassword(patient, newPassword);
                    default:
                        return Result<bool>.withError("Invalid user type provided");
                }
            }
            catch (Exception ex)
            {
                return Result<bool>.withError($"Unexpected error while changing password: {ex.Message}");
            }
        }

        // #Overloading
        private Result<bool> changePassword(Doctor doctor, string newPassword)
        {
            Result<List<Doctor>> doctorListResult = _doctorRepository.getAll();
            
            if (!doctorListResult.isSuccess)
            {
                return Result<bool>.withError($"Failed to retrieve doctor data: {doctorListResult.ErrorMessage}");
            }

            List<Doctor> doctorList = doctorListResult.Value ?? new List<Doctor>();

            Doctor? targetDoctor = doctorList.FirstOrDefault(d => d.doctorId == doctor.doctorId);

            if (targetDoctor == null)
            {
                return Result<bool>.withError("Doctor account not found");
            }

            targetDoctor.password = newPassword;

            Result<bool> saveResult = _doctorRepository.insertAll(doctorList);

            if (!saveResult.isSuccess)
            {
                return Result<bool>.withError($"Failed to save doctor password: {saveResult.ErrorMessage}");
            }

            return Result<bool>.withSuccess(true);
        }

        private Result<bool> changePassword(Patient patient, string newPassword)
        {
            Result<List<Patient>> patientListResult = _patientRepository.getAll();

            if (!patientListResult.isSuccess)
            {
                // #Extension Method
                return Result<bool>.withError($"Failed to retrieve patient data: {patientListResult.ErrorMessage}");
            }

            List<Patient> patientList = patientListResult.Value ?? new List<Patient>();

            Patient? targetPatient = patientList.FirstOrDefault(p => p.patientId == patient.patientId);

            if (targetPatient == null)
            {
                return Result<bool>.withError("Patient account not found");
            }

            targetPatient.password = newPassword;

            Result<bool> saveResult = _patientRepository.insertAll(patientList);

            if (!saveResult.isSuccess)
            {
                return Result<bool>.withError($"Failed to save patient password: {saveResult.ErrorMessage}");
            }

            return Result<bool>.withSuccess(true);
        }
    }
}
