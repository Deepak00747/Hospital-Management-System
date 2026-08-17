using Hospital_Management_System.Data;
using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;

namespace Hospital_Management_System.Controller
{
    internal class ViewPatientsByDoctorPageController
    {
        private IPatientRepository _patientRepository;
        private IDoctorRepository _doctorRepository;

        public ViewPatientsByDoctorPageController(IPatientRepository patientRepository, IDoctorRepository doctorRepository)
        {
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
        }

        public Result<List<PrintablePatient>> getPatientsByDoctor(string doctorId)
        {
            Result<List<Patient>> patientListResult = _patientRepository.getAll();
            if (patientListResult.isSuccess)
            {
                List<Patient>? patientList = patientListResult.Value;
                if (patientList == null)
                    return Result<List<PrintablePatient>>.withError("Patient's data is empty!");

                // Filter patients by the specific doctorId using LINQ
                IEnumerable<Patient> filteredPatients = patientList.Where(patient => patient.doctorId == doctorId);

                if (!filteredPatients.Any())
                    return Result<List<PrintablePatient>>.withError($"No patients found for doctor with ID: {doctorId}");

                // Get doctor information once for efficiency
                Result<List<Doctor>> doctorListResult = _doctorRepository.getAll();
                Doctor? targetDoctor = null;

                if (doctorListResult.isSuccess && doctorListResult.Value != null)
                {
                    targetDoctor = doctorListResult.Value.Find(doctor => doctor.doctorId == doctorId);
                }

                // Transform filtered patients to PrintablePatient objects
                IEnumerable<PrintablePatient> printablePatientList = filteredPatients.Select(patient => {
                    return new PrintablePatient(
                        $"{patient.firstName} {patient.lastName}",
                        (targetDoctor != null) ? $"{targetDoctor.firstName} {targetDoctor.lastName}" : "N/A",
                        patient.email,
                        patient.phone,
                        patient.address);
                });

                return Result<List<PrintablePatient>>.withSuccess(printablePatientList.ToList());
            }
            else
            {
                return Result<List<PrintablePatient>>.withError("There was a problem fetching patient list.");
            }
        }
    }
}
