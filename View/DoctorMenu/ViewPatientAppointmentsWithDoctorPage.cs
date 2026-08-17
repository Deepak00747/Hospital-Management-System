using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace Hospital_Management_System.View.DoctorMenu
{
    internal class ViewPatientAppointmentsWithDoctorPage
    {
        private readonly Doctor _loggedInDoctor;

        public ViewPatientAppointmentsWithDoctorPage(Doctor loggedInDoctor)
        {
            _loggedInDoctor = loggedInDoctor;
            DisplayPage();
        }

        private void DisplayPage()
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();
            AnsiConsole.WriteLine($"View Patient Appointments - Dr. {_loggedInDoctor.firstName} {_loggedInDoctor.lastName}");

            ViewPatientAppointmentsWithDoctorPageController controller = HospitalManagementSystem.serviceProvider!
                .GetRequiredService<ViewPatientAppointmentsWithDoctorPageController>();

            bool continueSearching = true;

            while (continueSearching)
            {
                string patientId = AnsiConsole.Prompt(
                    new TextPrompt<string>("[green]Enter Patient ID to view appointments:[/]")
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
                    DisplayPatientAndAppointments(patient, controller);
                }

                continueSearching = AnsiConsole.Confirm("[yellow]Would you like to search for another patient?[/]");

                if (continueSearching)
                {
                    AnsiConsole.Clear();
                    Utils.PrintTitle();
                    AnsiConsole.WriteLine($"View Patient Appointments - Dr. {_loggedInDoctor.firstName} {_loggedInDoctor.lastName}");
                }
            }

            Console.ReadKey();
        }

        private void DisplayPatientAndAppointments(Patient patient, ViewPatientAppointmentsWithDoctorPageController controller)
        {
            AnsiConsole.WriteLine();
            AnsiConsole.Write(new Rule($"[green]Patient: {patient.firstName} {patient.lastName}[/]").RuleStyle("grey"));
            AnsiConsole.WriteLine();

            Result<List<PrintableAppointment>> appointmentResult = controller
                .getAppointmentsBetweenPatientAndDoctor(patient.patientId, _loggedInDoctor);

            if (!appointmentResult.isSuccess)
            {
                AnsiConsole.WriteLine($"[red]Error loading appointments: {appointmentResult.ErrorMessage}[/]");
            }
            else if (appointmentResult.Value!.Count == 0)
            {
                AnsiConsole.WriteLine($"[yellow]No appointments found between {patient.firstName} {patient.lastName} and Dr. {_loggedInDoctor.firstName} {_loggedInDoctor.lastName}[/]");
            }
            else
            {
                AnsiConsole.WriteLine($"Appointments between {patient.firstName} {patient.lastName} and Dr. {_loggedInDoctor.firstName} {_loggedInDoctor.lastName}:");
                AnsiConsole.WriteLine();

                Table table = new Table();
                table.AddColumn(new TableColumn("Doctor").Centered());
                table.AddColumn(new TableColumn("Patient").Centered());
                table.AddColumn(new TableColumn("Description").Centered());

                appointmentResult.Value!.ForEach(appointment =>
                {
                    table.AddRow(new string[] {
                        appointment.doctorName,
                        $"{patient.firstName} {patient.lastName}",
                        appointment.description
                    });
                });

                AnsiConsole.Write(table);
                AnsiConsole.WriteLine($"\nTotal appointments: {appointmentResult.Value.Count}");
            }

            AnsiConsole.WriteLine();
        }
    }
}
