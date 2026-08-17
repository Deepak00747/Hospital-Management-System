using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;
using Hospital_Management_System.Utility;

namespace Hospital_Management_System.Controller
{
    
    internal class AddDoctorPageController
    {
        IDoctorRepository _doctorRepository;

        public AddDoctorPageController(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public Result<bool> AddDoctor(Doctor doctor)
        {
            // get doctor's list
            Result<List<Doctor>> doctorList = _doctorRepository.getAll();

            if (!doctorList.isSuccess)
            {
                return Result<bool>.withError(doctorList.ErrorMessage);
            }

            // sort list to get latest id
            doctorList.Value!.Sort((a,b)=>a.doctorId.CompareTo(b.doctorId));

            // get the latest id
            string lastId = doctorList.Value!.Last().doctorId;

            // split the id and prefix (format doctor + id (1,2,3...) ) and assign new id
            try
            {
                doctor.doctorId = "doctor" + (StringUtils.SplitId(lastId).number + 1);
            }
            catch (Exception)
            {
                doctor.doctorId = "doctor" + 1;
            }

            string password = StringUtils.generatePassword(7);

            doctor.password = password;

            MailHelper? mailHelper = new MailHelper();

            mailHelper.sendWelcomeMail(doctor.firstName, doctor.email, doctor.doctorId, password);

            mailHelper = null;

            GC.Collect(); // #GarbageCollection

            // add new doctor
            doctorList.Value!.Add(doctor);

            // insert the list of all doctor including new doctor
            _doctorRepository.insertAll(doctorList.Value!);

            return Result<bool>.withSuccess(true);
        }
        
    }
}
