using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Hospital_Management_System.View.DoctorMenu;
using Hospital_Management_System.View.PatientMenu;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace Hospital_Management_System.View.Common
{
    internal class ChangePasswordPage
    {
        private object userObject;
        public ChangePasswordPage(object user)
        {
            userObject = user;
            ShowChangePasswordForm();
        }
        private void ShowChangePasswordForm()
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();

            AnsiConsole.MarkupLine($"[bold blue]Change Password [/]");
            AnsiConsole.WriteLine(new string('-', 50));
            AnsiConsole.WriteLine();

            AnsiConsole.MarkupLine("[yellow]Please enter your new password for security purposes.[/]");
            AnsiConsole.WriteLine();

            string newPassword = AnsiConsole.Prompt(
                new TextPrompt<string>("Enter new password: ")
                    .Secret()
                    .Validate(password => password.Length >= 8
                        ? ValidationResult.Success()
                        : ValidationResult.Error("Password must be at least 6 characters long")));

            string confirmPassword = AnsiConsole.Prompt(
                new TextPrompt<string>("Confirm new password: ")
                    .Secret()
                    .Validate(password => password == newPassword
                        ? ValidationResult.Success()
                        : ValidationResult.Error("Passwords do not match")));

            ChangePasswordPageController controller = HospitalManagementSystem.serviceProvider!
                .GetRequiredService<ChangePasswordPageController>();

            Result<bool> result = controller.changePassword(userObject, newPassword);

            AnsiConsole.WriteLine();

            if (result.isSuccess)
            {
                try
                {
                    switch (userObject)
                    {
                        case Doctor doctor:
                            new DoctorMenuPage(doctor); return;
                        case Patient patient:
                            new PatientMenuPage(patient); return;
                        default:
                            return;
                    }
                }
                catch (Exception)
                {
                    return;
                }
            }
            else
            {
                AnsiConsole.MarkupLine($"[red]✗ Error: {result.ErrorMessage}[/]");
            }

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[dim]Press any key to continue...[/]");
            Console.ReadKey();
        }
    }
}
