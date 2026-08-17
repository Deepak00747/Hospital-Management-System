using Hospital_Management_System.Model;
using Hospital_Management_System.Repository;
using Hospital_Management_System.Utility;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Management_System.Controller
{
    internal class ViewDoctorDetailsPageController
    {
        private IDoctorRepository _doctorRepository;
        public ViewDoctorDetailsPageController(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public Result<Doctor> getDoctorDetails(string doctorId)
        {
            Result<List<Doctor>> doctorList = _doctorRepository.getAll();
            
            if(doctorList.isSuccess)
            {
                Doctor? doctor = doctorList.Value!.Find(doctor => doctor.doctorId == doctorId);
                if (doctor != null)
                    return Result<Doctor>.withSuccess(doctor);
                else
                    return Result<Doctor>.withError("Could'nt find the doctor");
            }

            return Result<Doctor>.withError("There was problem reading list of doctor");
        }
    }
}
