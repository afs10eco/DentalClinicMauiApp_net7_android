using DentalClinic.Mobile.Services;

namespace DentalClinic.Mobile.Pages;

public partial class HomePage : ContentPage
{
    private readonly AuthService _auth;

    public HomePage(AuthService auth)
    {
        InitializeComponent();
        _auth = auth;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var u = _auth.CurrentUser;
        WelcomeLabel.Text = u is null ? "Welcome" : $"Welcome, {u.Username} ({u.Role})";
    }

    private Task Nav(string route) => Shell.Current.GoToAsync(route);

    private async void OnUsers(object sender, EventArgs e) => await Nav(nameof(UsersPage));
    private async void OnDoctors(object sender, EventArgs e) => await Nav(nameof(DoctorsPage));
    private async void OnPatients(object sender, EventArgs e) => await Nav(nameof(PatientsPage));
    private async void OnAppointments(object sender, EventArgs e) => await Nav(nameof(AppointmentsPage));
    private async void OnReviews(object sender, EventArgs e) => await Nav(nameof(ReviewsPage));

    private async void OnLogout(object sender, EventArgs e)
    {
        _auth.Logout();
        await Shell.Current.GoToAsync("//Login");
    }
}
