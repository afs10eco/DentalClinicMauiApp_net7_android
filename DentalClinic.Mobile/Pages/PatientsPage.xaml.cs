using System.Collections.ObjectModel;
using DentalClinic.Mobile.Data;
using DentalClinic.Mobile.Models;

namespace DentalClinic.Mobile.Pages;

public partial class PatientsPage : ContentPage
{
    private readonly ClinicDatabase _db;
    private readonly ObservableCollection<Row> _rows = new();
    private Patient? _selected;

    public PatientsPage(ClinicDatabase db)
    {
        InitializeComponent();
        _db = db;
        List.ItemsSource = _rows;
        Dob.Date = DateTime.Today.AddYears(-20);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _db.InitializeAsync();
        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        _rows.Clear();
        foreach (var p in await _db.GetPatientsAsync())
            _rows.Add(new Row(p));
    }

    private void OnSelected(object sender, SelectionChangedEventArgs e)
    {
        var row = e.CurrentSelection.FirstOrDefault() as Row;
        _selected = row?.Entity;

        if (_selected is null) return;

        FullName.Text = _selected.FullName;
        Dob.Date = _selected.DateOfBirth;
        Phone.Text = _selected.Phone;
        Email.Text = _selected.Email;
        Msg.IsVisible = false;
    }

    private static bool IsEmailValid(string email) => string.IsNullOrWhiteSpace(email) || email.Contains("@");

    private async void OnSave(object sender, EventArgs e)
    {
        Msg.IsVisible = false;

        var name = FullName.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(name))
        {
            Msg.Text = "Nume obligatoriu.";
            Msg.IsVisible = true;
            return;
        }

        var email = Email.Text?.Trim() ?? "";
        if (!IsEmailValid(email))
        {
            Msg.Text = "Email invalid.";
            Msg.IsVisible = true;
            return;
        }

        var entity = _selected ?? new Patient();
        entity.FullName = name;
        entity.DateOfBirth = Dob.Date;
        entity.Phone = Phone.Text?.Trim() ?? "";
        entity.Email = email;

        await _db.SavePatientAsync(entity);
        await ReloadAsync();
        OnClear(sender, e);
    }

    private async void OnDelete(object sender, EventArgs e)
    {
        if (_selected is null) return;
        await _db.DeletePatientAsync(_selected);
        await ReloadAsync();
        OnClear(sender, e);
    }

    private void OnClear(object sender, EventArgs e)
    {
        _selected = null;
        FullName.Text = "";
        Dob.Date = DateTime.Today.AddYears(-20);
        Phone.Text = "";
        Email.Text = "";
        List.SelectedItem = null;
        Msg.IsVisible = false;
    }

    public sealed class Row
    {
        public Row(Patient entity) => Entity = entity;
        public Patient Entity { get; }
        public string Display => $"{Entity.FullName} • {Entity.Phone}";
    }
}
