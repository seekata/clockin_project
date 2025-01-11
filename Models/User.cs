using SQLite;

namespace ClockInProject.Models
{
    [Table("user")]
    public class User
    {
        [PrimaryKey, AutoIncrement, Column("id")]
        public int Id { get; set; }

        [Column("username")]
        public string Username { get; set; }

        [Column("password")]
        public string Password { get; set; }

        [Column("inserted_at")]
        public DateTime InsertedAt { get; set; }

        [Column("modified_at")]
        public DateTime ModifiedAt { get; set; }

        [Column("last_logged_in_at")]
        public DateTime LastLoggedInAt { get; set; }

        [Column("pomodoro_time")]
        public String PomodoroTime { get; set; }

        [Column("short_break_time")]
        public String ShortBreakTime { get; set; }

        [Column("long_break_time")]
        public String LongBreakTime { get; set; }

        [Column("background_color")]
        public String BackgroundColor { get; set; }

        [Column("xp")]
        public int XP { get; set; }

        [Column("hp")]
        public int HP { get; set; }

        [Column("lvl")]
        public int Lvl { get; set; }

        public User()
        {
            InsertedAt = DateTime.Now;
            ModifiedAt = InsertedAt;
            LastLoggedInAt = InsertedAt;
            PomodoroTime = "00:25:00";
            ShortBreakTime = "00:05:00";
            LongBreakTime = "00:15:00";
            BackgroundColor = "Tan";
            XP = 0;
            HP = 100;
            Lvl = 1;
        } 
    }
}
