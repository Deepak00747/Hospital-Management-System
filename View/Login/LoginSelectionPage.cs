using Hospital_Management_System.Data;
using Spectre.Console;

namespace Hospital_Management_System.UserInterface.Login
{
    internal class LoginSelectionPage
    {
        internal LoginSelectionPage() {
            
            AnsiConsole.Clear();
            Utils.PrintTitle();

            // Show Login UserType Selection
            string loginMenuSelection = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Who are [green]you[/]?")
                    .PageSize(3)
                    .AddChoices(new[] {
                        "Patient", "Doctor", "Admin"
                    }));

            UserType userType;
            if( Enum.TryParse(loginMenuSelection, out userType)) {
                // Load Login Page With Chosen UserType
                LoginPage loginPage = new LoginPage(userType);
                
            } else
            {
                // This should'nt happen ;)
                AnsiConsole.WriteLine("Something went wrong with Selection");
            }
        }
    }
}
