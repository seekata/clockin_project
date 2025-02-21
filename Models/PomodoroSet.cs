using SQLite;
using SQLiteNetExtensions.Attributes;

namespace ClockInProject.Models
{
    /////////////////////////////// Enum Definition ///////////////////////////////
    public enum PomodoroSetState
    {
        Started,
        Finished,
        Failed
    }

    [Table("pomodoro_sets")]
    public class PomodoroSet
    {
        /////////////////////////////// Primary Properties ///////////////////////////////
        [PrimaryKey, AutoIncrement, Column("id")]
        public int Id { get; set; }
       
        [Column("user_id")]
        public int UserId { get; set; }

        [Column("focus_route_id"), ForeignKey(typeof(FocusRoute)), Indexed]
        public int FocusRouteId { get; set; }

        /////////////////////////////// Timer Settings ///////////////////////////////
        [Column("pomodoro_time")]
        public int PomodoroTimeSeconds { get; set; }

        [Column("short_break_time")]
        public int ShortBreakTimeSeconds { get; set; }

        [Column("long_break_time")]
        public int LongBreakTimeSeconds { get; set; }

        /////////////////////////////// Game Stats ///////////////////////////////
        [Column("xp")]
        public int XP { get; set; }

        [Column("hp")]
        public int HP { get; set; }

        [Column("lvl")]
        public int Lvl { get; set; }

        /////////////////////////////// Metadata ///////////////////////////////
        [Column("inserted_at")]
        public DateTime InsertedAt { get; set; }

        [Column("modified_at")]
        public DateTime ModifiedAt { get; set; }

        [Column("state")]
        public string State { get; set; }

        /////////////////////////////// Relationships ///////////////////////////////
        [ManyToOne]
        public FocusRoute FocusRoute { get; set; }

        /////////////////////////////// Display Properties ///////////////////////////////
        [Ignore]
        public string DisplayValue => $"{InsertedAt.ToString("HH:mm:ss")} - {FocusRoute?.Name ?? "Unknown Route"} ({State})";

        [Ignore]
        public string WeeklyDisplayValue => $"{InsertedAt.ToString("MM/dd ddd", System.Globalization.CultureInfo.InvariantCulture)} - {FocusRoute?.Name ?? "Unknown Route"} ({State})";

        [Ignore]
        public string PomodoroTime
        {
            get => TimeSpan.FromSeconds(PomodoroTimeSeconds).ToString(@"mm\:ss");
            set => PomodoroTimeSeconds = (int)TimeSpan.ParseExact(value, @"mm\:ss", null).TotalSeconds;
        }

        [Ignore]
        public string ShortBreakTime
        {
            get => TimeSpan.FromSeconds(ShortBreakTimeSeconds).ToString(@"mm\:ss");
            set => ShortBreakTimeSeconds = (int)TimeSpan.ParseExact(value, @"mm\:ss", null).TotalSeconds;
        }

        [Ignore]
        public string LongBreakTime
        {
            get => TimeSpan.FromSeconds(LongBreakTimeSeconds).ToString(@"mm\:ss");
            set => LongBreakTimeSeconds = (int)TimeSpan.ParseExact(value, @"mm\:ss", null).TotalSeconds;
        }

        /////////////////////////////// Constructor ///////////////////////////////
        public PomodoroSet()
        {
            InsertedAt = DateTime.Now;
            ModifiedAt = InsertedAt;
            PomodoroTimeSeconds = 1500; // 25 minutes
            ShortBreakTimeSeconds = 300; // 5 minutes
            LongBreakTimeSeconds = 900; // 15 minutes
            State = PomodoroSetState.Started.ToString();
        }
    }
}
