using Hospital_Management_System.Model;

namespace Hospital_Management_System.Repository
{
    internal interface IDoctorRepository
    {
        Result<List<Doctor>> getAll();
        Result<bool> insertAll(List<Doctor> listOfDoctors);
    }
}
