using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace Hospital_Management_System.View.AdminMenu
{
    internal class ViewAllDoctorsPage
    {
        public ViewAllDoctorsPage() 
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();

            AnsiConsole.WriteLine("All Doctors");

            Table table = new Table();

            table.AddColumn(new TableColumn("Name").Centered());
            table.AddColumn(new TableColumn("Email Address").Centered());
            table.AddColumn(new TableColumn("Phone").Centered());
            table.AddColumn(new TableColumn("Address").Centered());

            ViewAllDoctorsPageController controller = HospitalManagementSystem.serviceProvider!.GetRequiredService<ViewAllDoctorsPageController>();
            Result<List<Doctor>> doctorListResult = controller.getAllDoctors();

            if (!doctorListResult.isSuccess)
                AnsiConsole.Write("Something went wrong!");
            else
            {
                doctorListResult.Value!.ForEach(
                    doctor=>{
                        table.AddRow(new string[] { $"{doctor.firstName} {doctor.lastName}", doctor.email, doctor.phone, doctor.address.ToString() });
                    });
                AnsiConsole.Write(table);
            }

            Console.ReadKey();
        }
    }
}
