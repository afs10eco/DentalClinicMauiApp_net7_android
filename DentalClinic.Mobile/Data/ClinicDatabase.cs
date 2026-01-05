using DentalClinic.Mobile.Models;
using SQLite;

namespace DentalClinic.Mobile.Data;

/// <summary>
/// SQLite database wrapper with CRUD for all entities.
/// </summary>
public sealed class ClinicDatabase
{
    private readonly Lazy<SQLiteAsyncConnection> _lazyConn = new(() =>
        new SQLiteAsyncConnection(
            Path.Combine(FileSystem.AppDataDirectory, "dentalclinic.db3"),
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache));

    private SQLiteAsyncConnection Db => _lazyConn.Value;

    public async Task InitializeAsync()
    {
        await Db.CreateTableAsync<User>();
        await Db.CreateTableAsync<Doctor>();
        await Db.CreateTableAsync<Patient>();
        await Db.CreateTableAsync<Appointment>();
        await Db.CreateTableAsync<Review>();

        // Seed admin user
        var hasUsers = (await Db.Table<User>().CountAsync()) > 0;
        if (!hasUsers)
        {
            await Db.InsertAsync(new User
            {
                Username = "admin",
                PasswordHash = Services.AuthService.HashPassword("admin123"),
                Role = "Admin"
            });
        }
    }

    public Task<List<User>> GetUsersAsync() => Db.Table<User>().OrderBy(x => x.Username).ToListAsync();
    public Task<User?> GetUserByUsernameAsync(string username) =>
        Db.Table<User>().Where(x => x.Username == username).FirstOrDefaultAsync();

    public Task<int> SaveUserAsync(User user) => user.Id == 0 ? Db.InsertAsync(user) : Db.UpdateAsync(user);
    public Task<int> DeleteUserAsync(User user) => Db.DeleteAsync(user);

    public Task<List<Doctor>> GetDoctorsAsync() => Db.Table<Doctor>().OrderBy(x => x.FullName).ToListAsync();
    public Task<Doctor?> GetDoctorAsync(int id) => Db.Table<Doctor>().Where(x => x.Id == id).FirstOrDefaultAsync();
    public Task<int> SaveDoctorAsync(Doctor doctor) => doctor.Id == 0 ? Db.InsertAsync(doctor) : Db.UpdateAsync(doctor);
    public Task<int> DeleteDoctorAsync(Doctor doctor) => Db.DeleteAsync(doctor);

    public Task<List<Patient>> GetPatientsAsync() => Db.Table<Patient>().OrderBy(x => x.FullName).ToListAsync();
    public Task<Patient?> GetPatientAsync(int id) => Db.Table<Patient>().Where(x => x.Id == id).FirstOrDefaultAsync();
    public Task<int> SavePatientAsync(Patient patient) => patient.Id == 0 ? Db.InsertAsync(patient) : Db.UpdateAsync(patient);
    public Task<int> DeletePatientAsync(Patient patient) => Db.DeleteAsync(patient);

    public Task<List<Appointment>> GetAppointmentsAsync() => Db.Table<Appointment>().OrderBy(x => x.ScheduledAt).ToListAsync();
    public Task<Appointment?> GetAppointmentAsync(int id) => Db.Table<Appointment>().Where(x => x.Id == id).FirstOrDefaultAsync();
    public Task<int> SaveAppointmentAsync(Appointment appt) => appt.Id == 0 ? Db.InsertAsync(appt) : Db.UpdateAsync(appt);
    public Task<int> DeleteAppointmentAsync(Appointment appt) => Db.DeleteAsync(appt);

    public Task<List<Review>> GetReviewsAsync() => Db.Table<Review>().OrderByDescending(x => x.CreatedAt).ToListAsync();
    public Task<Review?> GetReviewAsync(int id) => Db.Table<Review>().Where(x => x.Id == id).FirstOrDefaultAsync();
    public Task<int> SaveReviewAsync(Review review) => review.Id == 0 ? Db.InsertAsync(review) : Db.UpdateAsync(review);
    public Task<int> DeleteReviewAsync(Review review) => Db.DeleteAsync(review);
}
