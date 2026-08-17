
using Hospital_Management_System.Controller;
using Hospital_Management_System.Repository;
using Hospital_Management_System.UserInterface;
using Hospital_Management_System.UserInterface.Login;
using Hospital_Management_System.Utility;
using Microsoft.Extensions.DependencyInjection;

/// <summary>
///  Infrastructure - CSV, Email, DB
///  Domain
///  Services - Repository calls
/// </summary>

class HospitalManagementSystem()
{
    public static ServiceProvider? serviceProvider;
    public static void Main(string[] args)
    {
        // prints header
        Utils.PrintTitle();

        // for dependency injection
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);

        serviceProvider = serviceCollection.BuildServiceProvider();

        // entrypoint
        LoginSelectionPage login = new LoginSelectionPage();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // Register repository and controller
        services.AddSingleton<ICsvHandler, CsvHandler>();
        services.AddTransient<IAdminRepository, AdminRepository>();
        services.AddTransient<IPatientRepository, PatientRepository>();
        services.AddTransient<IDoctorRepository, DoctorRepository>();
        services.AddTransient<IAppointmentRepository, AppointmentRepository>();
        services.AddTransient<LoginPageController>();
        services.AddTransient<ViewAllDoctorsPageController>();
        services.AddTransient<ViewAllPatientsPageController>();
        services.AddTransient<ViewDoctorDetailsPageController>();
        services.AddTransient<ViewPatientDetailsPageController>();
        services.AddTransient<AddDoctorPageController>();
        services.AddTransient<AddPatientPageController>();
        services.AddTransient<ViewPatientAppointmentsPageController>();
        services.AddTransient<ChangePasswordPageController>();
        services.AddTransient<BookAppointmentPageController>();
        services.AddTransient<ViewPatientsByDoctorPageController>();
        services.AddTransient<ViewDoctorAppointmentsPageController>();
        services.AddTransient<ViewPatientByIdPageController>();
        services.AddTransient<ViewPatientAppointmentsWithDoctorPageController>();
    }

}