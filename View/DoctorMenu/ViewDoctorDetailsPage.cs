using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Spectre.Console;

namespace Hospital_Management_System.View.DoctorMenu
{
    internal class ViewDoctorDetailsPage
    {
        private Doctor doctor;

        public ViewDoctorDetailsPage(Doctor doctor)
        {
            this.doctor = doctor;
            printDoctorDetails();
        }

        private void printDoctorDetails()
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine($"[bold blue]Doctor Details[/]");
            AnsiConsole.WriteLine(new string('-', 50));

            AnsiConsole.MarkupLine($"[yellow]Doctor ID:[/] {doctor.doctorId}");
            AnsiConsole.MarkupLine($"[yellow]Name:[/] Dr. {doctor.firstName} {doctor.lastName}");
            AnsiConsole.MarkupLine($"[yellow]Email Address:[/] {doctor.email}");
            AnsiConsole.MarkupLine($"[yellow]Phone:[/] {doctor.phone}");
            AnsiConsole.MarkupLine($"[yellow]Address:[/] {doctor.address}");

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
            Console.ReadKey();
        }
    }
}
