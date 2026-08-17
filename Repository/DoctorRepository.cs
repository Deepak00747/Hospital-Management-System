using Hospital_Management_System.Model;
using Hospital_Management_System.Utility;


namespace Hospital_Management_System.Repository
{
    internal class DoctorRepository : IDoctorRepository
    {
        ICsvHandler csvHandler;
        public DoctorRepository(ICsvHandler csvHandler)
        {
            this.csvHandler = csvHandler;
        }
        public Result<List<Doctor>> getAll()
        {
            Result<string> doctorPathResult = SettingsExtractor.instance.doctorPath;

            if (!doctorPathResult.isSuccess && doctorPathResult.Value == null)
                return Result<List<Doctor>>.withError(doctorPathResult.ErrorMessage);

            string doctorPath = doctorPathResult.Value!;

            return csvHandler.ReadCSV<Doctor>(doctorPath);
        }

        public Result<bool> insertAll(List<Doctor> doctor)
        {
            Result<string> doctorPathResult = SettingsExtractor.instance.doctorPath;

            if (!doctorPathResult.isSuccess && doctorPathResult.Value == null)
                return Result<bool>.withError(doctorPathResult.ErrorMessage);

            string doctorPath = doctorPathResult.Value!;

            return csvHandler.WriteCSV(doctorPath, doctor);
        }
    }
}
