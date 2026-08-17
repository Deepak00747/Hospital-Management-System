using Hospital_Management_System.Model;
using Hospital_Management_System.Utility;

namespace Hospital_Management_System.Repository
{
    internal class PatientRepository : IPatientRepository
    {
        ICsvHandler csvHandler;
        public PatientRepository(ICsvHandler csvHandler)
        {
            this.csvHandler = csvHandler;
        }

        public Result<List<Patient>> getAll()
        {
            Result<string> patientPathResult = SettingsExtractor.instance.patientPath;

            if (!patientPathResult.isSuccess && patientPathResult.Value == null)
                return Result<List<Patient>>.withError(patientPathResult.ErrorMessage);

            string patientPath = patientPathResult.Value!;
            return csvHandler.ReadCSV<Patient>(patientPath);
        }

        public Result<bool> insertAll(List<Patient> listOfPatients)
        {
            Result<string> patientPathResult = SettingsExtractor.instance.patientPath;

            if (!patientPathResult.isSuccess && patientPathResult.Value == null)
                return Result<bool>.withError(patientPathResult.ErrorMessage);

            string patientPath = patientPathResult.Value!;

            return csvHandler.WriteCSV(patientPath, listOfPatients);
        }
    }
}
