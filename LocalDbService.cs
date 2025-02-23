using ClockInProject.Models;
using SQLite;
using SQLiteNetExtensionsAsync.Extensions;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace ClockInProject
{
    public class LocalDbService : IDisposable
    {
        /////////////////////////////// Database Configuration ///////////////////////////////
        private const string DB_NAME = "clockin.db";
        private readonly SQLiteAsyncConnection _connection;
        private readonly SQLiteConnection _syncConnection;
        private readonly ILogger<LocalDbService> _logger;
        private bool _disposed;

        public LocalDbService(ILogger<LocalDbService> logger)
        {
            _logger = logger;
            var db = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), DB_NAME);
            _connection = new SQLiteAsyncConnection(db);
            _syncConnection = new SQLiteConnection(db);
            
            InitializeDatabase().Wait();
        }

        private async Task InitializeDatabase()
        {
            try
            {
                // Create tables if they don't exist
                await _connection.CreateTableAsync<User>();
                await _connection.CreateTableAsync<FocusRoute>();
                await _connection.CreateTableAsync<PomodoroSet>();
                await _connection.CreateTableAsync<Models.Timer>();
                await _connection.CreateTableAsync<Streak>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize database");
                throw;
            }
        }

        /////////////////////////////// User Operations ///////////////////////////////
        public async Task<User> GetUserById(int id)
        {
            return await _connection.Table<User>().Where(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateUser(User user)
        {
            await _connection.InsertAsync(user);
        }

        public async Task UpdateUser(User user)
        {
            await _connection.UpdateAsync(user);
        }

        public async Task<User> GetFirstUser()
        {
            return await _connection.Table<User>().FirstOrDefaultAsync();
        }

        /////////////////////////////// Focus Route Operations ///////////////////////////////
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

        public async Task<List<FocusRoute>> GetAllFocusRoutesOrderByName()
        {
            return await _connection.Table<FocusRoute>().OrderBy(f => f.Name).ToListAsync();
        }

        /////////////////////////////// Pomodoro Set Operations ///////////////////////////////
        public async Task<PomodoroSet> GetPomodoroSetById(int id)
        {
            return await _connection.Table<PomodoroSet>().Where(f => f.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreatePomodoroSet(PomodoroSet pomodoro)
        {
            await _connection.InsertAsync(pomodoro);
        }

        public async Task UpdatePomodoroSet(PomodoroSet pomodoro)
        {
            await _connection.UpdateAsync(pomodoro);
        }

        public async Task DeletePomodoroSet(PomodoroSet pomodoro)
        {
            await _connection.DeleteAsync(pomodoro);
        }

        public async Task<List<PomodoroSet>> GetAllPomodoroSets()
        {
            return await _connection.Table<PomodoroSet>().ToListAsync();
        }

        public async Task<List<PomodoroSet>> GetTodaysPomodoroSets()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            
            var pomodoroSets = await _connection.GetAllWithChildrenAsync<PomodoroSet>(
                p => p.InsertedAt >= today && p.InsertedAt < tomorrow,
                recursive: true);
            pomodoroSets = pomodoroSets.OrderByDescending(p => p.InsertedAt).ToList();

            return pomodoroSets.OrderByDescending(p => p.InsertedAt).ToList();
        }

        public async Task<List<PomodoroSet>> GetLastWeekPomodoroSets()
        {
            var weekAgo = DateTime.Today.AddDays(-7);
            var tomorrow = DateTime.Today.AddDays(1);
            
            var pomodoroSets = await _connection.GetAllWithChildrenAsync<PomodoroSet>(
                p => p.InsertedAt >= weekAgo && p.InsertedAt < tomorrow,
                recursive: true);

            return pomodoroSets.OrderByDescending(p => p.InsertedAt).ToList();
        }

        /////////////////////////////// Timer Operations ///////////////////////////////
        public async Task<Models.Timer> GetTimerById(int id)
        {
            return await _connection.Table<Models.Timer>().Where(f => f.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateTimer(Models.Timer timer)
        {
            await _connection.InsertAsync(timer);
        }

        public async Task UpdateTimer(Models.Timer timer)
        {
            await _connection.UpdateAsync(timer);
        }

        public async Task DeleteTimer(Models.Timer timer)
        {
            await _connection.DeleteAsync(timer);
        }

        public async Task<List<Models.Timer>> GetAllTimers()
        {
            return await _connection.Table<Models.Timer>().ToListAsync();
        }

        public async Task<List<Models.Timer>> GetTodaysTimers()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            
            return await _connection.Table<Models.Timer>()
                                    .Where(t => t.StartedAt >= today && t.StartedAt < tomorrow)
                                    .OrderByDescending(t => t.StartedAt)
                                    .ToListAsync();
        }

        public async Task<List<Models.Timer>> GetWeeklyTimers()
        {
            var startDate = DateTime.Today.AddDays(-7);
            var endDate = DateTime.Today.AddDays(1);
            
            return await _connection.Table<Models.Timer>()
                                    .Where(t => t.StartedAt >= startDate && t.StartedAt < endDate)
                                    .OrderByDescending(t => t.StartedAt)
                                    .ToListAsync();
        }

        /////////////////////////////// Streak Operations ///////////////////////////////
        public async Task<Streak> GetTodayStreak(int userId)
        {
            var today = DateTime.Today;
            return await _connection.Table<Streak>()
                .Where(s => s.UserId == userId && s.Date == today)
                .FirstOrDefaultAsync();
        }

        public async Task<Streak> GetYesterdayStreak(int userId)
        {
            var yesterday = DateTime.Today.AddDays(-1);
            return await _connection.Table<Streak>()
                .Where(s => s.UserId == userId && s.Date == yesterday)
                .FirstOrDefaultAsync();
        }

        public async Task CreateStreak(Streak streak)
        {
            await _connection.InsertAsync(streak);
        }

        public async Task UpdateStreak(Streak streak)
        {
            await _connection.UpdateAsync(streak);
        }

        public async Task ProcessDailyStreak(PomodoroSet pomodoroSet)
        {
            var todayStreak = await GetTodayStreak(pomodoroSet.UserId);
            if (todayStreak != null)
            {
                return;
            }

            var yesterdayStreak = await GetYesterdayStreak(pomodoroSet.UserId);
            var newStreak = new Streak
            {
                UserId = pomodoroSet.UserId,
                PomodoroSetId = pomodoroSet.Id
            };

            if (yesterdayStreak != null)
            {
                newStreak.StreakCount = yesterdayStreak.StreakCount + 1;
                newStreak.XPBonus = CalculateStreakBonus(newStreak.StreakCount);
            }

            await CreateStreak(newStreak);

            var user = await GetUserById(pomodoroSet.UserId);
            if (user != null)
            {
                user.XP += newStreak.XPBonus;
                await UpdateUser(user);
            }
        }

        private int CalculateStreakBonus(int streakCount)
        {
            int baseXP = 10;
            int multiplier = (int)Math.Min(Math.Pow(2, (streakCount - 1) / 5), 10);
            return baseXP * multiplier;
        }

        /////////////////////////////// Statistics Operations ///////////////////////////////
        public async Task<List<(DateTime Date, int Count)>> GetDailyPomodoroCount(int daysBack = 7)
        {
            var startDate = DateTime.Today.AddDays(-daysBack + 1);
            var endDate = DateTime.Today.AddDays(1);
            
            var pomodoroSets = await _connection.Table<PomodoroSet>()
                .Where(p => p.InsertedAt >= startDate && p.InsertedAt < endDate)
                .ToListAsync();

            var allDates = Enumerable.Range(0, daysBack)
                .Select(offset => DateTime.Today.AddDays(-offset))
                .OrderBy(date => date);

            return allDates
                .GroupJoin(
                    pomodoroSets,
                    date => date.Date,
                    pomodoro => pomodoro.InsertedAt.Date,
                    (date, pomodoros) => (Date: date, Count: pomodoros.Count())
                )
                .OrderBy(x => x.Date)
                .ToList();
        }

        public async Task<List<(DateTime Date, int Count)>> GetPomodoroMonthlyCountByDay(DateTime date)
        {
            var startDate = new DateTime(date.Year, date.Month, 1);
            var endDate = startDate.AddMonths(1);

            return await GetPomodoroCountByDateRange(startDate, endDate);
        }

        public async Task<List<(DateTime Date, int Count)>> GetPomodoroCountByDateRange(DateTime startDate, DateTime endDate)
        {
            int daysInRange = (int)(endDate - startDate).TotalDays + 1;

            var pomodoroSets = await _connection.Table<PomodoroSet>()
                .Where(p => p.InsertedAt >= startDate && p.InsertedAt < endDate)
                .ToListAsync();

            var allDates = Enumerable.Range(0, daysInRange)
                .Select(offset => endDate.AddDays(-offset))
                .OrderBy(date => date);

            return allDates
                .GroupJoin(
                    pomodoroSets,
                    date => date.Date,
                    pomodoro => pomodoro.InsertedAt.Date,
                    (date, pomodoros) => (Date: date, Count: pomodoros.Count())
                )
                .OrderBy(x => x.Date)
                .ToList();
        }

        /////////////////////////////// Analytics Operations ///////////////////////////////
        public async Task<(DateTime First, DateTime Last)> GetPomodoroSetDateRange()
        {
            try
            {
                var firstDay = await _connection.Table<PomodoroSet>()
                    .OrderBy(p => p.InsertedAt)
                    .FirstOrDefaultAsync();

                var lastDay = await _connection.Table<PomodoroSet>()
                    .OrderByDescending(p => p.InsertedAt)
                    .FirstOrDefaultAsync();

                return (
                    First: firstDay?.InsertedAt.Date ?? DateTime.Today,
                    Last: lastDay?.InsertedAt.Date ?? DateTime.Today
                );
            }
            catch (Exception)
            {
                return (DateTime.Today, DateTime.Today);
            }
        }

        public async Task<List<(string RouteName, int Count)>> GetPomodoroCountByFocusRoute()
        {
            return await Task.Run(() => _syncConnection.Query<(string RouteName, int Count)>(@"
                WITH RouteStats AS (
                    SELECT 
                        fr.name as RouteName,
                        COUNT(ps.id) as Count,
                        CAST(COUNT(ps.id) AS FLOAT) / CAST((SELECT COUNT(*) FROM pomodoro_sets) AS FLOAT) as Percentage
                    FROM focus_routes fr
                    LEFT JOIN pomodoro_sets ps ON fr.id = ps.focus_route_id
                    GROUP BY fr.id, fr.name
                )
                SELECT 
                    CASE 
                        WHEN Percentage >= 0.05 THEN RouteName 
                        ELSE 'Other'
                    END as RouteName,
                    SUM(Count) as Count
                FROM RouteStats
                GROUP BY 
                    CASE 
                        WHEN Percentage >= 0.05 THEN RouteName 
                        ELSE 'Other'
                    END
                ORDER BY 
                    CASE 
                        WHEN RouteName = 'Other' THEN 1 
                        ELSE 0 
                    END,
                    Count DESC"));
        }

        public async Task<List<(DateTime Date, int Count, int TotalMinutes)>> GetWeeklyStats()
        {
            return await Task.Run(() => _syncConnection.Query<(DateTime Date, int Count, int TotalMinutes)>(@"
                WITH DailyStats AS (
                    SELECT 
                        date(ps.inserted_at) as Date,
                        COUNT(DISTINCT ps.id) as Count,
                        SUM(t.seconds) / 60 as TotalMinutes
                    FROM pomodoro_sets ps
                    LEFT JOIN timers t ON t.pomodoro_set_id = ps.id
                    WHERE ps.inserted_at >= datetime('now', '-7 days')
                    GROUP BY date(ps.inserted_at)
                )
                SELECT 
                    Date,
                    COALESCE(Count, 0) as Count,
                    COALESCE(TotalMinutes, 0) as TotalMinutes
                FROM DailyStats
                ORDER BY Date DESC"));
        }

        public async Task<List<(string RouteName, double AvgMinutes, int TotalSets)>> GetRouteEfficiency()
        {
            return await Task.Run(() => _syncConnection.Query<(string RouteName, double AvgMinutes, int TotalSets)>(@"
                WITH RouteStats AS (
                    SELECT 
                        fr.name as RouteName,
                        ROUND(AVG(CAST(t.seconds AS FLOAT) / 60.0), 2) as AvgMinutes,
                        COUNT(DISTINCT ps.id) as TotalSets,
                        CAST(COUNT(DISTINCT ps.id) AS FLOAT) / CAST((SELECT COUNT(*) FROM pomodoro_sets) AS FLOAT) as Percentage
                    FROM focus_routes fr
                    LEFT JOIN pomodoro_sets ps ON ps.focus_route_id = fr.id
                    LEFT JOIN timers t ON t.pomodoro_set_id = ps.id
                    GROUP BY fr.id, fr.name
                )
                SELECT 
                    CASE 
                        WHEN Percentage >= 0.05 THEN RouteName 
                        ELSE 'Other'
                    END as RouteName,
                    AVG(AvgMinutes) as AvgMinutes,
                    SUM(TotalSets) as TotalSets
                FROM RouteStats
                GROUP BY 
                    CASE 
                        WHEN Percentage >= 0.05 THEN RouteName 
                        ELSE 'Other'
                    END
                ORDER BY 
                    CASE 
                        WHEN RouteName = 'Other' THEN 1 
                        ELSE 0 
                    END,
                    TotalSets DESC"));
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _connection.CloseAsync().Wait();
                }
                _disposed = true;
            }
        }
    }
}
