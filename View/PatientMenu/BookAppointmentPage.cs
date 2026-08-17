using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace Hospital_Management_System.View.PatientMenu
{
    internal class BookAppointmentPage
    {
        public BookAppointmentPage(Patient patient)
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();
            AnsiConsole.WriteLine("Booking a new appointment.");

            // fetch doctors list
            ViewAllDoctorsPageController viewAllDoctorsController =
                HospitalManagementSystem.serviceProvider!.GetRequiredService<ViewAllDoctorsPageController>();

            Result<List<Doctor>> doctorListResult = viewAllDoctorsController.getAllDoctors();

            if (!doctorListResult.isSuccess || doctorListResult.Value == null || !doctorListResult.Value.Any())
            {
                AnsiConsole.WriteLine("No doctors available for appointment. Please try again later.");
                Console.ReadKey();
                return;
            }
            
            // prompt user to select doctor
            List<string> doctorOptions = doctorListResult.Value!
                .Select(doctor => doctor.ToString())
                .ToList();

            string selectedDoctorName = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Please choose a [green]doctor[/] for your appointment:")
                    .PageSize(10)
                    .AddChoices(doctorOptions));

            Doctor selectedDoctor = doctorListResult.Value!
                .First(doctor => $"Dr. {doctor.firstName} {doctor.lastName}" == selectedDoctorName);
       

            string description = AnsiConsole.Prompt(
                new TextPrompt<string>("Appointment Description: ")
                    .Validate(s => string.IsNullOrWhiteSpace(s)
                        ? ValidationResult.Error("Description cannot be empty")
                        : ValidationResult.Success()));

            Appointment appointment = new Appointment(
                patient.patientId,
                selectedDoctor.doctorId,
                description
            );

            BookAppointmentPageController addAppointmentController =
                HospitalManagementSystem.serviceProvider!.GetRequiredService<BookAppointmentPageController>();

            Result<bool> isAdded = addAppointmentController.AddAppointment(patient,appointment);

            if (isAdded.isSuccess)
            {
                AnsiConsole.WriteLine();
                AnsiConsole.MarkupLine($"[green]Appointment with Dr. {selectedDoctor.firstName} {selectedDoctor.lastName} booked successfully![/]");
                AnsiConsole.MarkupLine($"[dim]Description: {description}[/]");
            }
            else
            {
                AnsiConsole.MarkupLine($"[red]Error: {isAdded.ErrorMessage}[/]");
            }

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
            Console.ReadKey();
        }
    }
}
