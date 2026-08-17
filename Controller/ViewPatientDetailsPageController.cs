using Hospital_Management_System.Data;
using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;
using System.Numerics;

namespace Hospital_Management_System.Controller
{
    internal class ViewPatientDetailsPageController
    {
        private IDoctorRepository _doctorRepository;
        private IPatientRepository _patientRepository;
        public ViewPatientDetailsPageController(IDoctorRepository doctorRepository, IPatientRepository patientRepository)
        {
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
        }

        public Result<PrintablePatient> getPatientDetails(string patientId)
        {
            Result<List<Patient>> patientListResult = _patientRepository.getAll();

            if (patientListResult.isSuccess)
            {
                Patient? patient = patientListResult.Value!.Find(patient => patient.patientId == patientId);
                
                if (patient != null)
                {
                    string? doctorId = patient.doctorId;

                    PrintablePatient printablePatient;

                    if (doctorId == null) printablePatient = new PrintablePatient(
                              $"{patient.firstName} {patient.lastName}",
                              "N/A",
                              patient.email,
                              patient.phone,
                              patient.address);

                    Result<List<Doctor>> doctorListResult = _doctorRepository.getAll();

                    if (doctorListResult.isSuccess)
                    {
                        List<Doctor> doctorList = doctorListResult.Value!;

                        Doctor? doctor = doctorList.Find(doctor => doctor.doctorId == doctorId);

                        printablePatient = new PrintablePatient(
                            $"{patient.firstName} {patient.lastName}",
                            (doctor != null) ? $"{doctor.firstName} {doctor.lastName}" : "Error Fetching Doctor",
                            patient.email,
                            patient.phone,
                            patient.address);
                    }
                    else
                    {
                        printablePatient = new PrintablePatient(
                              $"{patient.firstName} {patient.lastName}",
                              "N/A",
                              patient.email,
                              patient.phone,
                              patient.address);
                    }
                        
                    return Result<PrintablePatient>.withSuccess(printablePatient);
                }
                else
                    return Result<PrintablePatient>.withError("Could'nt find the patient");
            }

            return Result<PrintablePatient>.withError("There was problem reading list of patient");
        }
    }
}
