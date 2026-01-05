using DentalClinic.Mobile.Data;
using DentalClinic.Mobile.Services;

namespace DentalClinic.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();

        builder.Services.AddSingleton<ClinicDatabase>();
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<INotificationService, NotificationService>();

        builder.Services.AddSingleton<AppShell>();

        // Pages
        builder.Services.AddTransient<Pages.LoginPage>();
        builder.Services.AddTransient<Pages.HomePage>();
        builder.Services.AddTransient<Pages.UsersPage>();
        builder.Services.AddTransient<Pages.DoctorsPage>();
        builder.Services.AddTransient<Pages.PatientsPage>();
        builder.Services.AddTransient<Pages.AppointmentsPage>();
        builder.Services.AddTransient<Pages.ReviewsPage>();

        return builder.Build();
    }
}
