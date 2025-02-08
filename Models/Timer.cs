using SQLite;

namespace ClockInProject.Models
{
    [Table("timers")]
    public class Timer
    {
        [PrimaryKey, AutoIncrement, Column("id")]
        public int Id { get; set; }

        [Column("pomodoro_time")]
        public String PomodoroTime { get; set; }

        [Column("short_break_time")]
        public String ShortBreakTime { get; set; }

        [Column("long_break_time")]
        public String LongBreakTime { get; set; }
    
    public Timer()
        {
            PomodoroTime = "00:25:00";
            ShortBreakTime = "00:05:00";
            LongBreakTime = "00:15:00";
        }
    }
}
