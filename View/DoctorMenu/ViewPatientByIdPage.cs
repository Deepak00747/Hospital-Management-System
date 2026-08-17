using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace Hospital_Management_System.View.AdminMenu
{
    internal class ViewPatientByIdPage
    {
        public ViewPatientByIdPage()
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();
            AnsiConsole.WriteLine("View Patient Details by ID");

            ViewPatientByIdPageController controller = HospitalManagementSystem.serviceProvider!
                .GetRequiredService<ViewPatientByIdPageController>();

            bool continueSearching = true;

            while (continueSearching)
            {
                string patientId = AnsiConsole.Prompt(
                    new TextPrompt<string>("[green]Enter Patient ID:[/]")
                        .PromptStyle("cyan")
                        .ValidationErrorMessage("[red]Patient ID cannot be empty[/]")
                        .Validate(id =>
                        {
                            if (string.IsNullOrWhiteSpace(id))
                                return ValidationResult.Error("[red]Patient ID is required[/]");
                            return ValidationResult.Success();
                        }));

                Result<Patient> patientResult = controller.getPatientById(patientId);

                if (!patientResult.isSuccess)
                {
                    AnsiConsole.WriteLine($"[red]Error: {patientResult.ErrorMessage}[/]");
                }
                else
                {
                    Patient patient = patientResult.Value!;
                    DisplayPatientDetails(patient, controller);
                }

                continueSearching = AnsiConsole.Confirm("[yellow]Would you like to search for another patient?[/]");

                if (continueSearching)
                {
                    AnsiConsole.Clear();
                    Utils.PrintTitle();
                    AnsiConsole.WriteLine("View Patient Details by ID");
                }
            }

            Console.ReadKey();
        }

        private void DisplayPatientDetails(Patient patient, ViewPatientByIdPageController controller)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule($"[green]Patient Details[/]").RuleStyle("grey"));
            AnsiConsole.WriteLine();

            AnsiConsole.WriteLine($"Patient ID: {patient.patientId}");
            AnsiConsole.WriteLine($"First Name: {patient.firstName}");
            AnsiConsole.WriteLine($"Last Name: {patient.lastName}");
            AnsiConsole.WriteLine($"Email: {patient.email}");
            AnsiConsole.WriteLine($"Phone: {patient.phone}");
            AnsiConsole.WriteLine($"Address: {patient.address}");

            if (!string.IsNullOrEmpty(patient.doctorId))
            {
                Result<Doctor> doctorResult = controller.getDoctorById(patient.doctorId);
                if (doctorResult.isSuccess)
                {
                    Doctor doctor = doctorResult.Value!;
                    AnsiConsole.WriteLine($"Assigned Doctor: Dr. {doctor.firstName} {doctor.lastName}");
                    AnsiConsole.WriteLine($"Doctor Email: {doctor.email}");
                    AnsiConsole.WriteLine($"Doctor Phone: {doctor.phone}");
                }
                else
                {
                    AnsiConsole.WriteLine($"Assigned Doctor: [red]Error loading doctor details[/]");
                }
            }
            else
            {
                AnsiConsole.WriteLine($"Assigned Doctor: [yellow]No doctor assigned[/]");
            }

            AnsiConsole.WriteLine();
        }
    }
}
