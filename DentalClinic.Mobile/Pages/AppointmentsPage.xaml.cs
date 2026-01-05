using System.Collections.ObjectModel;
using DentalClinic.Mobile.Data;
using DentalClinic.Mobile.Models;
using DentalClinic.Mobile.Services;

namespace DentalClinic.Mobile.Pages;

public partial class AppointmentsPage : ContentPage
{
    private readonly ClinicDatabase _db;
    private readonly INotificationService _notifications;

    private readonly ObservableCollection<Row> _rows = new();

    private List<Patient> _patients = new();
    private List<Doctor> _doctors = new();
    private Appointment? _selected;

    public AppointmentsPage(ClinicDatabase db, INotificationService notifications)
    {
        InitializeComponent();
        _db = db;
        _notifications = notifications;

        List.ItemsSource = _rows;

        Date.Date = DateTime.Today.AddDays(1);
        Time.Time = new TimeSpan(10, 0, 0);
        Status.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _db.InitializeAsync();

        _patients = await _db.GetPatientsAsync();
        _doctors = await _db.GetDoctorsAsync();

        PatientPicker.ItemsSource = _patients;
        PatientPicker.ItemDisplayBinding = new Binding(nameof(Patient.FullName));

        DoctorPicker.ItemsSource = _doctors;
        DoctorPicker.ItemDisplayBinding = new Binding(nameof(Doctor.FullName));

        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        _rows.Clear();
        foreach (var a in await _db.GetAppointmentsAsync())
        {
            var p = _patients.FirstOrDefault(x => x.Id == a.PatientId)?.FullName ?? $"Patient#{a.PatientId}";
            var d = _doctors.FirstOrDefault(x => x.Id == a.DoctorId)?.FullName ?? $"Doctor#{a.DoctorId}";
            _rows.Add(new Row(a, p, d));
        }
    }

    private void OnSelected(object sender, SelectionChangedEventArgs e)
    {
        var row = e.CurrentSelection.FirstOrDefault() as Row;
        _selected = row?.Entity;

        if (_selected is null) return;

        PatientPicker.SelectedItem = _patients.FirstOrDefault(x => x.Id == _selected.PatientId);
        DoctorPicker.SelectedItem = _doctors.FirstOrDefault(x => x.Id == _selected.DoctorId);

        Date.Date = _selected.ScheduledAt.Date;
        Time.Time = _selected.ScheduledAt.TimeOfDay;

        Notes.Text = _selected.Notes;

        var status = _selected.Status;
        Status.SelectedItem = new[] { "Scheduled", "Completed", "Canceled" }.Contains(status) ? status : "Scheduled";

        Msg.IsVisible = false;
    }

    private async void OnSave(object sender, EventArgs e)
    {
        Msg.IsVisible = false;

        if (PatientPicker.SelectedItem is not Patient patient)
        {
            Msg.Text = "Selectează pacient.";
            Msg.IsVisible = true;
            return;
        }

        if (DoctorPicker.SelectedItem is not Doctor doctor)
        {
            Msg.Text = "Selectează doctor.";
            Msg.IsVisible = true;
            return;
        }

        var scheduled = Date.Date + Time.Time;
        if (scheduled < DateTime.Now.AddMinutes(5))
        {
            Msg.Text = "Data programării trebuie să fie în viitor.";
            Msg.IsVisible = true;
            return;
        }

        var status = (Status.SelectedItem as string) ?? "Scheduled";

        var appt = _selected ?? new Appointment();
        appt.PatientId = patient.Id;
        appt.DoctorId = doctor.Id;
        appt.ScheduledAt = scheduled;
        appt.Notes = Notes.Text?.Trim() ?? "";
        appt.Status = status;

        await _db.SaveAppointmentAsync(appt);

        await _notifications.EnsurePermissionAsync();
        await _notifications.ScheduleAppointmentReminderAsync(appt, patient.FullName, doctor.FullName);

        await ReloadAsync();
        OnClear(sender, e);
    }

    private async void OnDelete(object sender, EventArgs e)
    {
        if (_selected is null) return;

        await _db.DeleteAppointmentAsync(_selected);
        await _notifications.CancelAppointmentReminderAsync(_selected.Id);

        await ReloadAsync();
        OnClear(sender, e);
    }

    private void OnClear(object sender, EventArgs e)
    {
        _selected = null;
        PatientPicker.SelectedItem = null;
        DoctorPicker.SelectedItem = null;
        Date.Date = DateTime.Today.AddDays(1);
        Time.Time = new TimeSpan(10, 0, 0);
        Notes.Text = "";
        Status.SelectedIndex = 0;
        List.SelectedItem = null;
        Msg.IsVisible = false;
    }

    public sealed class Row
    {
        public Row(Appointment entity, string patient, string doctor)
        {
            Entity = entity;
            Patient = patient;
            Doctor = doctor;
        }

        public Appointment Entity { get; }
        public string Patient { get; }
        public string Doctor { get; }
        public string Display =>
            $"{Entity.ScheduledAt:yyyy-MM-dd HH:mm} • {Patient} • {Doctor} • {Entity.Status}";
    }
}
