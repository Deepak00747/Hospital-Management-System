using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;
using Hospital_Management_System.Utility;
using MailKit.Net.Smtp;
using MimeKit;
using static Hospital_Management_System.UserInterface.Utils;

namespace Hospital_Management_System.Controller
{

    internal class AddPatientPageController
    {
        IPatientRepository _patientRepository;
        public AddPatientPageController(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public Result<bool> AddPatient(Patient patient)
        {
            Result<List<Patient>> patientList = _patientRepository.getAll();

            if (!patientList.isSuccess)
            {
                return Result<bool>.withError(patientList.ErrorMessage);
            }

            patientList.Value!.Sort((a, b) => a.patientId.CompareTo(b.patientId));

            string lastId = patientList.Value!.Last().patientId;

            IdSplitter idSplitter = new IdSplitter(StringUtils.SplitId); //#Delegate

            try
            {
                patient.patientId = "patient" + (idSplitter(lastId).number + 1);
            }
            catch (Exception)
            {
                patient.patientId = "patient" + 1;
            }

            string password = StringUtils.generatePassword(7);

            patient.password = password;

            MailHelper? mailHelper = new MailHelper();

            mailHelper.sendWelcomeMail(patient.firstName, patient.email, patient.patientId, password);

            mailHelper = null;

            GC.Collect(); // #GarbageCollection

            patientList.Value!.Add(patient);

            _patientRepository.insertAll(patientList.Value!);

            return Result<bool>.withSuccess(true);
        }
    }
}
