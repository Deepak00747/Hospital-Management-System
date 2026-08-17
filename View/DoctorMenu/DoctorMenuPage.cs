using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Hospital_Management_System.UserInterface.Login;
using Hospital_Management_System.View.AdminMenu;
using Hospital_Management_System.View.DoctorMenu;
using Spectre.Console;

namespace Hospital_Management_System.View.DoctorMenu
{
    internal class DoctorMenuPage
    {
        /* Doctor Operations
         * 
         * List Doctor Details 
         * List Patients
         * List Appointments
         * Check Particular Patient
         * List Appointments With Patient
         * Log Out
         * Exit
         */

        private static string[] options = {
            "List Doctor Details",
            "List Patients",
            "List Appointments",
            "Check Particular Patient",
            "List Appointments With Patient",
            "Log Out",
            "Exit"
        };

        Doctor doctor;

        internal DoctorMenuPage(Doctor doctor)
        {
            this.doctor = doctor;
            AnsiConsole.Clear();
            Utils.PrintTitle();
            AnsiConsole.WriteLine($"Welcome Dr. {doctor.firstName} {doctor.lastName}!");

            string doctorMenuSelection = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Please choose an [green]option[/]?")
                    .PageSize(8)
                    .AddChoices(options));

            Action[] optionMappedFunctions = {
                listDoctorDetails,
                listPatients,
                listAppointments,
                checkParticularPatient,
                listAppointmentsWithPatient,
                logOut,
                exit
            };

            int index = options.ToList().FindIndex(delegate (string option) { return option == doctorMenuSelection; });
            optionMappedFunctions[index]();
        }

        private void listDoctorDetails()
        {
            new ViewDoctorDetailsPage(doctor);
        }

        private void listPatients()
        {
            new ViewPatientsByDoctorPage(doctor);
        }

        private void listAppointments()
        {
            new ViewDoctorAppointmentsPage(doctor);
        }

        private void checkParticularPatient()
        {
            new ViewPatientByIdPage();
        }

        private void listAppointmentsWithPatient()
        {
            new ViewPatientAppointmentsWithDoctorPage(doctor);
        }

        private void logOut()
        {
            new LoginSelectionPage();
        }

        private void exit()
        {
            AnsiConsole.Clear();
            System.Environment.Exit(0);
        }
    }
}
