using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace Hospital_Management_System.View.AdminMenu
{
    internal class ViewDoctorDetailsPage
    {
        public ViewDoctorDetailsPage() => printPrompt();
        public ViewDoctorDetailsPage(string? doctorId)
        {
            if(doctorId == null)
            {
                AnsiConsole.WriteLine("This patient has no assigned doctor!");
                return;
            }

            if (!findAndPrintDoctor(doctorId!)) AnsiConsole.WriteLine("Doctor record could'nt be found!");

        }

        private void printPrompt()
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();

            string doctorId = AnsiConsole.Prompt(new TextPrompt<string>("Enter doctor's id to check details. "));

            if (findAndPrintDoctor(doctorId)) return;

            bool confirmation = AnsiConsole.Prompt(new ConfirmationPrompt("Doctor record couldn't be found! Confirm to try again!"));

            if (confirmation) printPrompt(); else return;

        }

        private bool findAndPrintDoctor(string doctorId)
        {
            ViewDoctorDetailsPageController viewDoctorDetailsPageController = HospitalManagementSystem.serviceProvider!.GetRequiredService<ViewDoctorDetailsPageController>();

            Result<Doctor> doctorResult = viewDoctorDetailsPageController.getDoctorDetails(doctorId);

            if (!doctorResult.isSuccess) return false;

            Doctor doctor = doctorResult.Value!;

            Table table = new Table();

            table.AddColumn(new TableColumn("Name").Centered());
            table.AddColumn(new TableColumn("Email Address").Centered());
            table.AddColumn(new TableColumn("Phone").Centered());
            table.AddColumn(new TableColumn("Address").Centered());

            table.AddRow(new string[] { $"{doctor.firstName} {doctor.lastName}", doctor.email, doctor.phone, doctor.address.ToString() });

            AnsiConsole.Write(table);

            return true;
        }




    }
}
