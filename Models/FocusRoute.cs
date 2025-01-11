using SQLite;

namespace ClockInProject.Models
{
    [Table("focus_routes")]
    public class FocusRoute
    {
        [PrimaryKey, AutoIncrement, Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("inserted_at")]
        public DateTime InsertedAt { get; set; }

        [Column("modified_at")]
        public DateTime ModifiedAt { get; set; }

        public FocusRoute()
        {
            InsertedAt = DateTime.Now;
            ModifiedAt = InsertedAt;
        }

    }
}
