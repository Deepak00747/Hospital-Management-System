using Hospital_Management_System.Controller;
using Hospital_Management_System.Data;
using Hospital_Management_System.Model;
using Hospital_Management_System.View.AdminMenu;
using Hospital_Management_System.View.Common;
using Hospital_Management_System.View.DoctorMenu;
using Hospital_Management_System.View.PatientMenu;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace Hospital_Management_System.UserInterface.Login
{
    internal class LoginPage
    {
        internal LoginPage(UserType userType)
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();

            AnsiConsole.MarkupLine($"[bold] {userType.ToString()} Login \n[/]");
            var userId = AnsiConsole.Prompt(
                new TextPrompt<string>("Enter ID:"));

            var password = AnsiConsole.Prompt(
                new TextPrompt<string>("Enter Password:").Secret());

            LoginPageController loginPageController = HospitalManagementSystem.serviceProvider!.GetRequiredService<LoginPageController>();

            Identity identity = new Identity(userId, password);
            
            switch (userType)
            {
                case UserType.Admin:
                    Result<Admin> admin = loginPageController.checkAdminCredentials(identity);
                    if (!admin.isSuccess) AnsiConsole.Markup($"[red]{admin.ErrorMessage}[/]");
                    else if (password.Length == 7) new ChangePasswordPage(admin.Value!);
                    else new AdminMenuPage(admin.Value!);
                    break;
                case UserType.Patient:
                    Result<Patient> patient = loginPageController.checkPatientCredentials(identity);
                    if (!patient.isSuccess) AnsiConsole.Markup($"[red]{patient.ErrorMessage}[/]");
                    else if (password.Length == 7) new ChangePasswordPage(patient.Value!);
                    else new PatientMenuPage(patient.Value!);
                    break;
                case UserType.Doctor:
                    Result<Doctor> doctor = loginPageController.checkDoctorCredentials(identity);
                    if (!doctor.isSuccess) AnsiConsole.Markup($"[red]{doctor.ErrorMessage}[/]");
                    else new DoctorMenuPage(doctor.Value!);
                    break;
            }

            Console.ReadKey();
        }
    }
}
