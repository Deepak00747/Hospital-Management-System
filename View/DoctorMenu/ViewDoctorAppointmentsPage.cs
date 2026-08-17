using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace Hospital_Management_System.View.DoctorMenu
{
    internal class ViewDoctorAppointmentsPage
    {
        public ViewDoctorAppointmentsPage(Doctor doctor)
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();
            AnsiConsole.WriteLine($"Appointments for Dr. {doctor.firstName} {doctor.lastName}");

            ViewDoctorAppointmentsPageController controller = HospitalManagementSystem.serviceProvider!
                .GetRequiredService<ViewDoctorAppointmentsPageController>();

            Result<List<PrintableAppointment>> appointmentListResult = controller.getDoctorAppointments(doctor);

            if (!appointmentListResult.isSuccess)
                AnsiConsole.WriteLine($"Error: {appointmentListResult.ErrorMessage}");
            else if (appointmentListResult.Value!.Count < 1)
                AnsiConsole.WriteLine("No Appointments!");
            else
            {
                Table table = new Table();
                table.AddColumn(new TableColumn("Doctor").Centered());
                table.AddColumn(new TableColumn("Patient").Centered());
                table.AddColumn(new TableColumn("Description").Centered());

                appointmentListResult.Value!.ForEach(
                    appointmentWithPatient =>
                    {
                        table.AddRow(new string[] {
                            appointmentWithPatient.doctorName,
                            appointmentWithPatient.patientName,
                            appointmentWithPatient.description,
                        });
                    });

                AnsiConsole.Write(table);
                AnsiConsole.WriteLine($"\nTotal appointments: {appointmentListResult.Value.Count}");
            }

            Console.ReadKey();
        }
    }
}
