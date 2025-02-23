using SQLite;

namespace ClockInProject.Models
{
    /////////////////////////////// Enums ///////////////////////////////
    public enum HairColor
    {
        Black,
        Brown,
        Blond,
        Red
    }

    public enum ShirtColor
    {
        Red,
        Green,
        Blue
    }

    public enum BackgroundColor
    {
        Pink,
        Blue,
        Tan
    }

    [Table("user")]
    public class User
    {
        /////////////////////////////// Primary Properties ///////////////////////////////
        [PrimaryKey, AutoIncrement, Column("id")]
        public int Id { get; set; }

        [Column("username")]
        public string Username { get; set; }

        [Column("password")]
        public string Password { get; set; }

        /////////////////////////////// Timestamps ///////////////////////////////
        [Column("inserted_at")]
        public DateTime InsertedAt { get; set; }

        [Column("modified_at")]
        public DateTime ModifiedAt { get; set; }

        [Column("last_logged_in_at")]
        public DateTime LastLoggedInAt { get; set; }

        /////////////////////////////// Timer Settings ///////////////////////////////
        [Column("pomodoro_time")]
        public int PomodoroTimeSeconds { get; set; }

        [Column("short_break_time")]
        public int ShortBreakTimeSeconds { get; set; }

        [Column("long_break_time")]
        public int LongBreakTimeSeconds { get; set; }

        /////////////////////////////// Customization ///////////////////////////////
        [Column("background_color")]
        public string BackgroundColor { get; set; }

        [Column("hair")]
        public string Hair { get; set; }

        [Column("shirt")]
        public string Shirt { get; set; }

        /////////////////////////////// Game Stats ///////////////////////////////
        [Column("xp")]
        public int XP { get; set; }

        [Column("hp")]
        public int HP { get; set; }

        [Column("lvl")]
        public int Lvl { get; set; }

        [Column("death_count")]
        public int DeathCount { get; set; }

        /////////////////////////////// Time conversion properties ///////////////////////////////
        [Ignore]
        public string PomodoroTime
        {
            get => TimeSpan.FromSeconds(PomodoroTimeSeconds).ToString(@"mm\:ss");
            set
            {
                if (TimeSpan.TryParseExact(value, @"mm\:ss", null, out TimeSpan result) && 
                    result.TotalSeconds > 0)
                {
                    PomodoroTimeSeconds = (int)result.TotalSeconds;
                }
            }
        }

        [Ignore]
        public string ShortBreakTime
        {
            get => TimeSpan.FromSeconds(ShortBreakTimeSeconds).ToString(@"mm\:ss");
            set
            {
                if (TimeSpan.TryParseExact(value, @"mm\:ss", null, out TimeSpan result) && 
                    result.TotalSeconds > 0)
                {
                    ShortBreakTimeSeconds = (int)result.TotalSeconds;
                }
            }
        }

        [Ignore]
        public string LongBreakTime
        {
            get => TimeSpan.FromSeconds(LongBreakTimeSeconds).ToString(@"mm\:ss");
            set
            {
                if (TimeSpan.TryParseExact(value, @"mm\:ss", null, out TimeSpan result) && 
                    result.TotalSeconds > 0)
                {
                    LongBreakTimeSeconds = (int)result.TotalSeconds;
                }
            }
        }

        /////////////////////////////// Constructors ///////////////////////////////
        public User()
        {
            InsertedAt = DateTime.Now;
            ModifiedAt = InsertedAt;
            LastLoggedInAt = InsertedAt;
            PomodoroTimeSeconds = 1500; // 25 minutes
            ShortBreakTimeSeconds = 300; // 5 minutes
            LongBreakTimeSeconds = 900; // 15 minutes
            BackgroundColor = Models.BackgroundColor.Tan.ToString(); // Default background color
            Hair = HairColor.Black.ToString(); // Default hair color
            Shirt = ShirtColor.Red.ToString(); // Default shirt color
            XP = 0;
            HP = 100;
            Lvl = 1;
            DeathCount = 0; // Initialize death count
        } 
    }
}
