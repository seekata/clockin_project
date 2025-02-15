using SQLite;
using SQLiteNetExtensions.Attributes;

namespace ClockInProject.Models
{
    [Table("pomodoro_sets")]
    public class PomodoroSet
    {
        [PrimaryKey, AutoIncrement, Column("id")]
        public int Id { get; set; }
       
        [Column("user_id")]
        public int UserId { get; set; }

        [Column("focus_route_id"), ForeignKey(typeof(FocusRoute)), Indexed]
        public int FocusRouteId { get; set; }

        [Column("pomodoro_time")]
        public String PomodoroTime { get; set; }

        [Column("short_break_time")]
        public String ShortBreakTime { get; set; }

        [Column("long_break_time")]
        public String LongBreakTime { get; set; }

        [Column("xp")]
        public int XP { get; set; }

        [Column("hp")]
        public int HP { get; set; }

        [Column("lvl")]
        public int Lvl { get; set; }

        [Column("inserted_at")]
        public DateTime InsertedAt { get; set; }

        [Column("modified_at")]
        public DateTime ModifiedAt { get; set; }

        [ManyToOne]
        public FocusRoute FocusRoute { get; set; }

        [Ignore]
        public string DisplayValue => $"{InsertedAt.ToString("HH:mm:ss")} - {FocusRoute?.Name ?? "Unknown Route"}";

        [Ignore]
        public string WeeklyDisplayValue => $"{InsertedAt.ToString("MM/dd ddd", System.Globalization.CultureInfo.InvariantCulture)} - {FocusRoute?.Name ?? "Unknown Route"}";

        public PomodoroSet()
        {
            InsertedAt = DateTime.Now;
            ModifiedAt = InsertedAt;
            PomodoroTime = "00:25:00";
            ShortBreakTime = "00:05:00";
            LongBreakTime = "00:15:00";
        }
    }
}
