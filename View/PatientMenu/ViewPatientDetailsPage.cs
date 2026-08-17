using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Spectre.Console;


namespace Hospital_Management_System.View.PatientMenu
{

    internal class ViewPatientDetailsPage
    {
        private Patient patient;

        public ViewPatientDetailsPage(Patient patient)
        {
            this.patient = patient;
            printPatientDetails();
        }

        private void printPatientDetails()
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine($"[bold blue]Patient Details[/]");
            AnsiConsole.WriteLine(new string('-', 50));
            AnsiConsole.MarkupLine($"[yellow]Patient ID:[/] {patient.patientId}");
            AnsiConsole.MarkupLine($"[yellow]Name:[/] {patient.firstName} {patient.lastName}");
            AnsiConsole.MarkupLine($"[yellow]Email Address:[/] {patient.email}");
            AnsiConsole.MarkupLine($"[yellow]Address:[/] {patient.address}");

            AnsiConsole.WriteLine();

            AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
            Console.ReadKey();
        }
    }
}
