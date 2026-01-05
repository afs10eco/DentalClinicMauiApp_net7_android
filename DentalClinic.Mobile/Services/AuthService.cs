using System.Security.Cryptography;
using System.Text;
using DentalClinic.Mobile.Data;
using DentalClinic.Mobile.Models;

namespace DentalClinic.Mobile.Services;

/// <summary>
/// Basic authentication + role storage.
/// </summary>
public sealed class AuthService
{
    private readonly ClinicDatabase _db;

    public AuthService(ClinicDatabase db) => _db = db;

    public User? CurrentUser { get; private set; }

    public async Task<bool> LoginAsync(string username, string password)
    {
        await _db.InitializeAsync();

        var user = await _db.GetUserByUsernameAsync(username.Trim());
        if (user is null)
            return false;

        var hash = HashPassword(password);
        if (!CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(user.PasswordHash),
                Encoding.UTF8.GetBytes(hash)))
            return false;

        CurrentUser = user;
        return true;
    }

    public void Logout() => CurrentUser = null;

    public static string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? string.Empty));
        return Convert.ToHexString(bytes);
    }
}
