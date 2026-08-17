using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Hospital_Management_System.UserInterface.Login;
using Hospital_Management_System.View.AdminMenu;
using Spectre.Console;

namespace Hospital_Management_System.View.PatientMenu
{
    internal class PatientMenuPage
    {
        /* Patient Operations
         * 
         * List Patient Details 
         * List My Doctor Details 
         * List All Appointments 
         * Book Appointment
         * Log Out
         * Exit
         */

        private static string[] options = { "List Patient Details", "List My Doctor Details", "List All Appointments", "Book Appointment", "Log Out", "Exit" };
        Patient patient;

        internal PatientMenuPage(Patient patient)
        {
            this.patient = patient;
            AnsiConsole.Clear();
            Utils.PrintTitle();
            AnsiConsole.WriteLine($"Welcome {patient.firstName} {patient.lastName}!");

            string patientMenuSelection = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Please choose an [green]option[/]?")
                    .PageSize(7)
                    .AddChoices(options));

            Action[] optionMappedFunctions = {
                listPatientDetails,
                listMyDoctorDetails,
                listAllAppointments,
                bookAppointment,
                logOut,
                exit
            };

            int index = options.ToList().FindIndex(delegate (string option) { return option == patientMenuSelection; });

            optionMappedFunctions[index]();
        }

        private void listPatientDetails()
        {
            new ViewPatientDetailsPage(patient);
        }

        private void listMyDoctorDetails()
        {
            new ViewDoctorDetailsPage(patient.doctorId);
        }

        private void listAllAppointments()
        {
            new ViewPatientAppointmentsPage(patient);
        }

        private void bookAppointment()
        {
            new BookAppointmentPage(patient);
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
