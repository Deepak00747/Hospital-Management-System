using Hospital_Management_System.Controller;
using Hospital_Management_System.Model;
using Hospital_Management_System.UserInterface;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using System.Text.RegularExpressions;

namespace Hospital_Management_System.View.AdminMenu
{
    internal class AddPatientPage
    {
        public AddPatientPage()
        {
            AnsiConsole.Clear();
            Utils.PrintTitle();

            AnsiConsole.WriteLine("Registering a new patient.");

            var emailRx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            var phoneRx = new Regex(@"^\+?\d{7,15}$");
            var digitsRx = new Regex(@"^\d+$");

            string firstName,
            lastName,
            email,
            phone,
            streetNo,
            streetName,
            city,
            state;

            firstName = AnsiConsole.Prompt(
                  new TextPrompt<string>("First Name: ")
                      .Validate(s => string.IsNullOrWhiteSpace(s)
                          ? ValidationResult.Error("First name cannot be empty")
                          : ValidationResult.Success()));

            lastName = AnsiConsole.Prompt(
               new TextPrompt<string>("Last Name: ")
                   .Validate(s => string.IsNullOrWhiteSpace(s)
                       ? ValidationResult.Error("Last name cannot be empty")
                       : ValidationResult.Success()));

            email = AnsiConsole.Prompt(
               new TextPrompt<string>("Email: ")
                   .Validate(s => emailRx.IsMatch(s)
                       ? ValidationResult.Success()
                       : ValidationResult.Error("Enter a valid email address")));

            phone = AnsiConsole.Prompt(
               new TextPrompt<string>("Phone: ")
                   .Validate(s => phoneRx.IsMatch(s)
                       ? ValidationResult.Success()
                       : ValidationResult.Error("Enter a valid phone number")));

            streetNo = AnsiConsole.Prompt(
               new TextPrompt<string>("Street No: ")
                   .Validate(s => digitsRx.IsMatch(s)
                       ? ValidationResult.Success()
                       : ValidationResult.Error("Street number must be digits only")));

            streetName = AnsiConsole.Prompt(
               new TextPrompt<string>("Street Name: ")
                   .Validate(s => string.IsNullOrWhiteSpace(s)
                       ? ValidationResult.Error("Street name cannot be empty")
                       : ValidationResult.Success()));

            city = AnsiConsole.Prompt(
               new TextPrompt<string>("City: ")
                   .Validate(s => string.IsNullOrWhiteSpace(s)
                       ? ValidationResult.Error("City cannot be empty")
                       : ValidationResult.Success()));

            state = AnsiConsole.Prompt(
               new TextPrompt<string>("State: ")
                   .Validate(s => string.IsNullOrWhiteSpace(s)
                       ? ValidationResult.Error("State cannot be empty")
                       : ValidationResult.Success()));


            AddPatientPageController addPatientPageController = HospitalManagementSystem.serviceProvider!.GetRequiredService<AddPatientPageController>();

            Patient patient = new Patient("", firstName, lastName, null , email, phone, "" , new Address(streetNo, streetName, city, state));
            Result<bool> isAdded = addPatientPageController.AddPatient(patient);

            if (isAdded.Value!)
                AnsiConsole.WriteLine($"Patient {firstName} {lastName} added successfully");
            else
                AnsiConsole.WriteLine(isAdded.ErrorMessage);
        }
    }
}

