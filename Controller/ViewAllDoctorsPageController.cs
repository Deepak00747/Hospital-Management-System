using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;

namespace Hospital_Management_System.Controller
{
    internal class ViewAllDoctorsPageController
    {
        private IDoctorRepository _doctorRepository;
        public ViewAllDoctorsPageController(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public Result<List<Doctor>> getAllDoctors()
        {
            return _doctorRepository.getAll();
        }

    }
}
