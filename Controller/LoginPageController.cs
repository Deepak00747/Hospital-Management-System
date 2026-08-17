using Hospital_Management_System.Data;
using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;
using Hospital_Management_System.Utility;


namespace Hospital_Management_System.Controller
{

    internal class LoginPageController
    {
        private readonly IAdminRepository _adminRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IPatientRepository _patientRepository;
        public LoginPageController(
            IAdminRepository adminRepository,
            IPatientRepository patientRepository,
            IDoctorRepository doctorRepository)
        {
            _adminRepository = adminRepository;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
        }
        public Result<Admin> checkAdminCredentials(Identity identity)
        {
            Result<List<Admin>> resultList  = _adminRepository.getAll();

            if (!resultList.isSuccess) return Result<Admin>.withError(resultList.ErrorMessage);

            Admin? admin = resultList.Value!.Find(x => x.adminId == identity.id && x.password == identity.password);

            return admin != null ?
                Result<Admin>.withSuccess(admin) :
                Result<Admin>.withError("Incorrect Admin Credentials!");
        }
        public Result<Patient> checkPatientCredentials(Identity identity)
        {
            Result<List<Patient>> resultList = _patientRepository.getAll();

            if (!resultList.isSuccess) return Result<Patient>.withError(resultList.ErrorMessage);

            Patient? patient = resultList.Value!.Find(x => x.patientId == identity.id && x.password == identity.password);

            return patient != null ?
                Result<Patient>.withSuccess(patient) :
                Result<Patient>.withError("Incorrect Patient Credentials!");
        }
        public Result<Doctor> checkDoctorCredentials(Identity identity)
        {
            Result<List<Doctor>> resultList = _doctorRepository.getAll();
            
            if (!resultList.isSuccess) return  Result<Doctor>.withError(resultList.ErrorMessage);

            Doctor? doctor = resultList.Value!.Find(x => x.doctorId == identity.id && x.password == identity.password);
            //Console.WriteLine(resultList.Value!.First().address.streetName);

            return doctor != null ?
                 Result<Doctor>.withSuccess(doctor) :
                 Result<Doctor>.withError("Incorrect Doctor Credentials!");

        }
    }
}
