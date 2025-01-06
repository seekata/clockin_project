using ClockInProject.Models;
using SQLite;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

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
        }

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
    }
}
