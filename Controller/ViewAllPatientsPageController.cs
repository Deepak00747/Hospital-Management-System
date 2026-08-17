using Hospital_Management_System.Data;
using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;


namespace Hospital_Management_System.Controller
{
    internal class ViewAllPatientsPageController
    {
        private IPatientRepository _patientRepository;
        private IDoctorRepository _doctorRepository;
        public ViewAllPatientsPageController(IPatientRepository patientRepository, IDoctorRepository doctorRepository)
        {
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
        }

        public Result<List<PrintablePatient>> getAllPatients ()
        {
            
            Result<List<Patient>> patientListResult = _patientRepository.getAll();

            if (patientListResult.isSuccess)
            {
                List<Patient>? patientList = patientListResult.Value;

                if (patientList == null)
                    return Result<List<PrintablePatient>>.withError("Patient's data is empty!");

                IEnumerable<PrintablePatient> printablePatientList = patientList.Select( patient => {
                    string? doctorId = patient.doctorId;

                    Result<List<Doctor>> doctorListResult = _doctorRepository.getAll();

                    if (doctorListResult.isSuccess)
                    {
                        List<Doctor> doctorList = doctorListResult.Value!;

                        Doctor? doctor = doctorList.Find(doctor => doctor.doctorId == doctorId);

                        return new PrintablePatient(
                            $"{patient.firstName} {patient.lastName}",
                            (doctor != null) ? $"{doctor.firstName} {doctor.lastName}" : "N/A",
                            patient.email,
                            patient.phone,
                            patient.address);
                    }

                    return new PrintablePatient(
                           $"{patient.firstName} {patient.lastName}",
                           "N/A",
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
