using Spectre.Console;

namespace Hospital_Management_System.UserInterface
{
    public class Utils
    {
        public static void PrintTitle()
        {
            var rule = new Rule("[bold yellow]Hospital Management System (25620699)[/]");
            rule.Justification = Justify.Center;
            AnsiConsole.Write(rule);
        }
        
       
    }
}
