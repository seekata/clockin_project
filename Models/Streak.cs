using SQLite;
using SQLiteNetExtensions.Attributes;

namespace ClockInProject.Models
{
    [Table("streaks")]
    public class Streak
    {
        [PrimaryKey, AutoIncrement, Column("id")]
        public int Id { get; set; }

        [Column("user_id"), ForeignKey(typeof(User)), Indexed]
        public int UserId { get; set; }

        [Column("pomodoro_set_id"), ForeignKey(typeof(PomodoroSet)), Indexed]
        public int PomodoroSetId { get; set; }

        [Column("streak_count")]
        public int StreakCount { get; set; }

        [Column("xp_bonus")]
        public int XPBonus { get; set; }

        [Column("date")]
        public DateTime Date
        {
            get => DateTime.SpecifyKind(date, DateTimeKind.Local);
            set => date = DateTime.SpecifyKind(value, DateTimeKind.Local);
        }
        private DateTime date;

        [Column("inserted_at")]
        public DateTime InsertedAt { get; set; }

        [Column("modified_at")]
        public DateTime ModifiedAt { get; set; }

        [ManyToOne]
        public User User { get; set; }

        [ManyToOne]
        public PomodoroSet PomodoroSet { get; set; }

        public Streak()
        {
            InsertedAt = DateTime.Now;
            ModifiedAt = InsertedAt;
            Date = DateTime.Today;
            StreakCount = 1;
            XPBonus = 10; // Base XP bonus for a streak
        }
    }
} 