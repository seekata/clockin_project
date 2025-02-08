using ClockInProject.Models;
using SQLite;

namespace ClockInProject
{
    public class LocalDbService
    {
        private const string DB_NAME = "clockin.db";
        private readonly SQLiteAsyncConnection _connection;

        public LocalDbService()
        {
            var db = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), DB_NAME);

            _connection = new SQLiteAsyncConnection(db);
            _connection.CreateTableAsync<User>(); //.Wait();
            _connection.CreateTableAsync<FocusRoute>(); //.Wait();
        }

        // User
        public async Task<User> GetUserById(int id)
        {
            return await _connection.Table<User>().Where(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task<User> GetUserByUsernameAndPassword(string username, string password)
        {
            return await _connection.Table<User>().Where(u => u.Username == username && u.Password == password).FirstOrDefaultAsync();
        }

        public async Task CreateUser(User user)
        {
            await _connection.InsertAsync(user);
        }

        public async Task UpdateUser(User user)
        {
            await _connection.UpdateAsync(user);
        }

        public async Task DeleteUser(User user)
        {
            await _connection.DeleteAsync(user);
        }
        public async Task<User> GetFirstUser()
        {
            return await _connection.Table<User>().FirstOrDefaultAsync();
        }

        // FocusRoute
        public async Task<FocusRoute> GetFocusRouteById(int id)
        {
            return await _connection.Table<FocusRoute>().Where(f => f.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateFocusRoute(FocusRoute focusRoute)
        {
            await _connection.InsertAsync(focusRoute);
        }

        public async Task UpdateFocusRoute(FocusRoute focusRoute)
        {
            await _connection.UpdateAsync(focusRoute);
        }

        public async Task DeleteFocusRoute(FocusRoute focusRoute)
        {
            await _connection.DeleteAsync(focusRoute);
        }
        public async Task<List<FocusRoute>> GetAllFocusRoutes()
        {
            return await _connection.Table<FocusRoute>().ToListAsync();
        }

    }
}
