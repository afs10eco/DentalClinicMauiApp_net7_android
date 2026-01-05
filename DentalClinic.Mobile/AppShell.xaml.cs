using DentalClinic.Mobile.Pages;

namespace DentalClinic.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
        Routing.RegisterRoute(nameof(UsersPage), typeof(UsersPage));
        Routing.RegisterRoute(nameof(DoctorsPage), typeof(DoctorsPage));
        Routing.RegisterRoute(nameof(PatientsPage), typeof(PatientsPage));
        Routing.RegisterRoute(nameof(AppointmentsPage), typeof(AppointmentsPage));
        Routing.RegisterRoute(nameof(ReviewsPage), typeof(ReviewsPage));
    }
}
