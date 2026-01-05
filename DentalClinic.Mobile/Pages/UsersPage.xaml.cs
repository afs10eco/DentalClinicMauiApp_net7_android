using System.Collections.ObjectModel;
using DentalClinic.Mobile.Data;
using DentalClinic.Mobile.Models;
using DentalClinic.Mobile.Services;

namespace DentalClinic.Mobile.Pages;

public partial class UsersPage : ContentPage
{
    private readonly ClinicDatabase _db;
    private readonly AuthService _auth;
    private readonly ObservableCollection<Row> _rows = new();
    private User? _selected;

    public UsersPage(ClinicDatabase db, AuthService auth)
    {
        InitializeComponent();
        _db = db;
        _auth = auth;
        List.ItemsSource = _rows;

        Role.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_auth.CurrentUser?.Role != "Admin")
        {
            await DisplayAlert("Access", "Doar Admin poate gestiona users.", "OK");
            await Shell.Current.GoToAsync("..");
            return;
        }

        await _db.InitializeAsync();
        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        _rows.Clear();
        foreach (var u in await _db.GetUsersAsync())
            _rows.Add(new Row(u));
    }

    private void OnSelected(object sender, SelectionChangedEventArgs e)
    {
        var row = e.CurrentSelection.FirstOrDefault() as Row;
        _selected = row?.Entity;

        if (_selected is null)
            return;

        Username.Text = _selected.Username;
        Role.SelectedItem = _selected.Role;
        Password.Text = string.Empty;
        Msg.IsVisible = false;
    }

    private async void OnSave(object sender, EventArgs e)
    {
        Msg.IsVisible = false;

        var username = Username.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(username))
        {
            Msg.Text = "Username obligatoriu.";
            Msg.IsVisible = true;
            return;
        }

        var role = (Role.SelectedItem as string) ?? "Admin";
        var pwd = Password.Text ?? "";

        var entity = _selected ?? new User();

        entity.Username = username;
        entity.Role = role;

        if (entity.Id == 0)
        {
            if (string.IsNullOrWhiteSpace(pwd))
            {
                Msg.Text = "Parola obligatorie la creare.";
                Msg.IsVisible = true;
                return;
            }
            entity.PasswordHash = AuthService.HashPassword(pwd);
        }
        else if (!string.IsNullOrWhiteSpace(pwd))
        {
            entity.PasswordHash = AuthService.HashPassword(pwd);
        }

        await _db.SaveUserAsync(entity);
        await ReloadAsync();
        OnClear(sender, e);
    }

    private async void OnDelete(object sender, EventArgs e)
    {
        if (_selected is null) return;

        if (_selected.Username == "admin")
        {
            await DisplayAlert("Stop", "Nu poți șterge user-ul admin.", "OK");
            return;
        }

        await _db.DeleteUserAsync(_selected);
        await ReloadAsync();
        OnClear(sender, e);
    }

    private void OnClear(object sender, EventArgs e)
    {
        _selected = null;
        Username.Text = string.Empty;
        Password.Text = string.Empty;
        Role.SelectedIndex = 0;
        List.SelectedItem = null;
        Msg.IsVisible = false;
    }

    public sealed class Row
    {
        public Row(User entity) => Entity = entity;
        public User Entity { get; }
        public string Display => $"{Entity.Username} ({Entity.Role})";
    }
}
