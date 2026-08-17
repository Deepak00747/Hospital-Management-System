using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;


namespace Hospital_Management_System.View.AdminMenu
{
    internal class ViewPatientDetailsPage
    {
        public ViewPatientDetailsPage() => printPrompt();
        
        private void printPrompt()
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();

            string patientId = AnsiConsole.Prompt(new TextPrompt<string>("Enter patient's id to check details. "));

            ViewPatientDetailsPageController viewPatientDetailsPageController = HospitalManagementSystem.serviceProvider!.GetRequiredService<ViewPatientDetailsPageController>();

            Result<PrintablePatient> patientResult = viewPatientDetailsPageController.getPatientDetails(patientId);

            if (patientResult.isSuccess)
            {
                PrintablePatient patient = patientResult.Value!;

                Table table = new Table();

                table.AddColumn(new TableColumn("Name").Centered());
                table.AddColumn(new TableColumn("Email Address").Centered());
                table.AddColumn(new TableColumn("Phone").Centered());
                table.AddColumn(new TableColumn("Address").Centered());

                table.AddRow(new [] { patient.patientName, patient.doctorName, patient.email, patient.address.ToString() });

                AnsiConsole.Write(table);
            }


            bool confirmation = AnsiConsole.Prompt(new ConfirmationPrompt("Patient record couldn't be found! Confirm to try again!"));

            if (confirmation) printPrompt(); else return;

        }
    }
}
