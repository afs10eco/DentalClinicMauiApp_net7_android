using System.Collections.ObjectModel;
using DentalClinic.Mobile.Data;
using DentalClinic.Mobile.Models;
using DentalClinic.Mobile.Services;

namespace DentalClinic.Mobile.Pages;

public partial class ReviewsPage : ContentPage
{
    private readonly ClinicDatabase _db;
    private readonly AuthService _auth;

    private readonly ObservableCollection<Row> _rows = new();

    private List<Appointment> _appointments = new();
    private List<Doctor> _doctors = new();
    private Review? _selected;

    public ReviewsPage(ClinicDatabase db, AuthService auth)
    {
        InitializeComponent();
        _db = db;
        _auth = auth;

        List.ItemsSource = _rows;
        Rating.Text = "5";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _db.InitializeAsync();

        _appointments = (await _db.GetAppointmentsAsync())
            .Where(a => a.Status == "Completed")
            .ToList();

        _doctors = await _db.GetDoctorsAsync();

        AppointmentPicker.ItemsSource = _appointments;
        AppointmentPicker.ItemDisplayBinding = new Binding(nameof(Appointment.ScheduledAt), stringFormat: "{0:yyyy-MM-dd HH:mm}");

        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        _rows.Clear();
        foreach (var r in await _db.GetReviewsAsync())
        {
            var appt = _appointments.FirstOrDefault(a => a.Id == r.AppointmentId);
            var dt = appt?.ScheduledAt.ToString("yyyy-MM-dd HH:mm") ?? $"Appt#{r.AppointmentId}";
            _rows.Add(new Row(r, dt));
        }
    }

    private void OnSelected(object sender, SelectionChangedEventArgs e)
    {
        var row = e.CurrentSelection.FirstOrDefault() as Row;
        _selected = row?.Entity;

        if (_selected is null) return;

        AppointmentPicker.SelectedItem = _appointments.FirstOrDefault(a => a.Id == _selected.AppointmentId);
        Rating.Text = _selected.Rating.ToString();
        Notes.Text = _selected.Notes;
        Msg.IsVisible = false;
    }

    private async void OnSave(object sender, EventArgs e)
    {
        Msg.IsVisible = false;

        if (AppointmentPicker.SelectedItem is not Appointment appt)
        {
            Msg.Text = "Selectează programarea (Completed).";
            Msg.IsVisible = true;
            return;
        }

        if (!int.TryParse(Rating.Text?.Trim(), out var rating) || rating < 1 || rating > 5)
        {
            Msg.Text = "Rating trebuie 1..5.";
            Msg.IsVisible = true;
            return;
        }

        // For demo: review is tied to the appointment doctor.
        var review = _selected ?? new Review();
        review.AppointmentId = appt.Id;
        review.DoctorId = appt.DoctorId;
        review.Rating = rating;
        review.Notes = Notes.Text?.Trim() ?? "";
        review.CreatedAt = DateTime.UtcNow;

        // Authorization: only Admin can edit/delete any; Doctor can add but not delete others.
        if (_auth.CurrentUser?.Role == "Doctor" && review.Id != 0)
        {
            Msg.Text = "Doctor nu poate edita review existent.";
            Msg.IsVisible = true;
            return;
        }

        await _db.SaveReviewAsync(review);
        await ReloadAsync();
        OnClear(sender, e);
    }

    private async void OnDelete(object sender, EventArgs e)
    {
        if (_selected is null) return;

        if (_auth.CurrentUser?.Role != "Admin")
        {
            await DisplayAlert("Access", "Doar Admin poate șterge review.", "OK");
            return;
        }

        await _db.DeleteReviewAsync(_selected);
        await ReloadAsync();
        OnClear(sender, e);
    }

    private void OnClear(object sender, EventArgs e)
    {
        _selected = null;
        AppointmentPicker.SelectedItem = null;
        Rating.Text = "5";
        Notes.Text = "";
        List.SelectedItem = null;
        Msg.IsVisible = false;
    }

    public sealed class Row
    {
        public Row(Review entity, string apptDisplay)
        {
            Entity = entity;
            ApptDisplay = apptDisplay;
        }

        public Review Entity { get; }
        public string ApptDisplay { get; }
        public string Display => $"{ApptDisplay} • Rating {Entity.Rating}/5\n{Entity.Notes}";
    }
}
