using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;


namespace Hospital_Management_System.View.PatientMenu
{
    internal class ViewPatientAppointmentsPage
    {
        public ViewPatientAppointmentsPage(Patient patient)
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();
            AnsiConsole.WriteLine($"Appointments for {patient.firstName} {patient.lastName}");

            ViewPatientAppointmentsPageController controller = HospitalManagementSystem.serviceProvider!.GetRequiredService<ViewPatientAppointmentsPageController>();
            Result<List<PrintableAppointment>> appointmentListResult = controller.getPatientAppointments(patient);

            if (!appointmentListResult.isSuccess)
                AnsiConsole.Write(appointmentListResult.ErrorMessage);
            else if (appointmentListResult.Value!.Count < 1) AnsiConsole.Write("No Appointments!");
            else
            {
                Table table = new Table();
                table.AddColumn(new TableColumn("Doctor").Centered());
                table.AddColumn(new TableColumn("Patient").Centered());
                table.AddColumn(new TableColumn("Description").Centered());

                appointmentListResult.Value!.ForEach(
                    appointmentWithDoctor =>
                    {
                        table.AddRow(new string[] {
                    appointmentWithDoctor.doctorName,
                    $"{patient.firstName} {patient.lastName}",
                    appointmentWithDoctor.description,
                        });
                    });
                AnsiConsole.Write(table);
            }
            Console.ReadKey();
        }

    }
}
