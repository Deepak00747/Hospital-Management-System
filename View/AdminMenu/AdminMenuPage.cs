using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Hospital_Management_System.UserInterface.Login;
using Spectre.Console;


namespace Hospital_Management_System.View.AdminMenu
{
    internal class AdminMenuPage
    {
        /* Admin Operations
         * 
         * 
         * List all doctors
         * Check doctor details
         * List all patients
         * Check patient details
         * Add doctor
         * Add patient
         * Logout
         * Exit
         */

        private static string[] options = { "List all doctors", "Check doctor details", "List all patients", "Check patient details", "Add doctor", "Add patient", "Log Out", "Exit" };

        Admin admin;
        internal AdminMenuPage(Admin admin)
        {
            this.admin = admin;
            AnsiConsole.Clear();
            Utils.PrintTitle();

            AnsiConsole.WriteLine($"Welcome {admin.firstName} {admin.lastName}!");

            string adminMenuSelection = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Please choose an [green]option[/]?")
                    .PageSize(9)
                    .AddChoices(options));

            Action[] optionMappedFunctions =  { 
                listAllDoctor ,
                checkDoctorDetails, 
                listAllPatients, 
                checkPatientDetails, 
                addDoctor, 
                addPatient, 
                logOut, 
                exit};

            int index = options.ToList().FindIndex( delegate (string option) { return option == adminMenuSelection; });
     
            optionMappedFunctions[index]();
        }

        private void listAllDoctor()
        {
            new ViewAllDoctorsPage();
        }

        private void checkDoctorDetails()
        {
            new ViewDoctorDetailsPage();
        }

        private void listAllPatients()
        {
            new ViewAllPatientsPage();
        }

        private void checkPatientDetails()
        {
            new ViewPatientDetailsPage();
        }

        private void addDoctor()
        {
            new AddDoctorPage();
        }

        private void addPatient()
        {
            new AddPatientPage();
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
