using SQLite;

namespace ClockInProject.Models
{
    [Table("timers")]
    public class Timer
    {
        /////////////////////////////// Database Properties ///////////////////////////////
        [PrimaryKey, AutoIncrement, Column("id")]
        public int Id { get; set; }

        [Column("pomodoro_set_id")]
        public int PomodoroSetId { get; set; }

        [Column("lap")]
        public int Lap { get; set; }

        [Column("seconds")]
        public int Seconds { get; set; }

        [Column("extra_seconds")]
        public int ExtraSeconds { get; set; }

        // [pomodoro, short_break, long_break]
        [Column("type")]
        public String Type { get; set; }

        // [started, paused, cancelled, finished]
        [Column("state")]
        public String State { get; set; }

        [Column("started_at")]
        public DateTime StartedAt { get; set; }

        [Column("finished_at")]
        public DateTime FinishedAt { get; set; }

        [Column("inserted_at")]
        public DateTime InsertedAt { get; set; }

        [Column("modified_at")]
        public DateTime ModifiedAt { get; set; }

        /////////////////////////////// Display Properties ///////////////////////////////
        [Ignore]
        public string DisplayValue => $"L{Lap} {Type} {TimeString}";

        [Ignore]
        public string TimeString
        {
            get => TimeSpan.FromSeconds(Seconds).ToString(@"mm\:ss");
            set => Seconds = (int)TimeSpan.ParseExact(value, @"mm\:ss", null).TotalSeconds;
        }

        /////////////////////////////// Constructor ///////////////////////////////
        public Timer()
        {
            Lap = 1;
            State = "started";
            Type = "pomodoro";
            ExtraSeconds = 0;
            InsertedAt = DateTime.Now;
            ModifiedAt = InsertedAt;
        }
    }
}
