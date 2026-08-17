using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace Hospital_Management_System.View.AdminMenu
{
    internal class ViewPatientsByDoctorPage
    {
        private readonly Doctor _doctor;

        public ViewPatientsByDoctorPage(Doctor doctor)
        {
            _doctor = doctor;
            DisplayPatients();
        }

        private void DisplayPatients()
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();
            AnsiConsole.WriteLine($"Patients for Dr. {_doctor.firstName} {_doctor.lastName}");

            Table table = new Table();
            table.AddColumn(new TableColumn("Patient").Centered());
            table.AddColumn(new TableColumn("Doctor").Centered());
            table.AddColumn(new TableColumn("Email Address").Centered());
            table.AddColumn(new TableColumn("Phone").Centered());
            table.AddColumn(new TableColumn("Address").Centered());

            ViewPatientsByDoctorPageController controller = HospitalManagementSystem.serviceProvider!
                .GetRequiredService<ViewPatientsByDoctorPageController>();

            Result<List<PrintablePatient>> patientListResult = controller.getPatientsByDoctor(_doctor.doctorId);

            if (!patientListResult.isSuccess)
            {
                AnsiConsole.WriteLine($"Error: {patientListResult.ErrorMessage}");
            }
            else
            {
                patientListResult.Value!.ForEach(patient => {
                    table.AddRow(new[] {
                        patient.patientName,
                        patient.doctorName,
                        patient.email,
                        patient.phone.ToString(),
                        patient.address.ToString()
                    });
                });

                AnsiConsole.Write(table);
                AnsiConsole.WriteLine($"\nTotal patients: {patientListResult.Value.Count}");
            }

            Console.ReadKey();
        }
    }
}
