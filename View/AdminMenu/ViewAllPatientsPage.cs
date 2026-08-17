using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;


namespace Hospital_Management_System.View.AdminMenu
{
    internal class ViewAllPatientsPage
    {
        public ViewAllPatientsPage()
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();

            AnsiConsole.WriteLine("All Patients");

            Table table = new Table();

            table.AddColumn(new TableColumn("Patient").Centered());
            table.AddColumn(new TableColumn("Doctor").Centered());
            table.AddColumn(new TableColumn("Email Address").Centered());
            table.AddColumn(new TableColumn("Phone").Centered());
            table.AddColumn(new TableColumn("Address").Centered());

            ViewAllPatientsPageController controller = HospitalManagementSystem.serviceProvider!.GetRequiredService<ViewAllPatientsPageController>();
            Result<List<PrintablePatient>> patientListResult = controller.getAllPatients();

            if (!patientListResult.isSuccess)
                AnsiConsole.Write(patientListResult.ErrorMessage);
            else
            {
                patientListResult.Value!.ForEach(
                    patient => {
                        table.AddRow(new [] { patient.patientName, patient.doctorName, patient.email, patient.phone.ToString(), patient.address.ToString() });
                    });
                AnsiConsole.Write(table);
            }

            Console.ReadKey();
        }
    }
}
