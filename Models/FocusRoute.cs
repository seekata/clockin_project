using SQLite;
using SQLiteNetExtensions.Attributes;

namespace ClockInProject.Models
{
    [Table("focus_routes")]
    public class FocusRoute
    {
        /////////////////////////////// Primary Properties ///////////////////////////////
        [PrimaryKey, AutoIncrement, Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; }

        /////////////////////////////// Timestamps ///////////////////////////////
        [Column("inserted_at")]
        public DateTime InsertedAt { get; set; }

        [Column("modified_at")]
        public DateTime ModifiedAt { get; set; }

        /////////////////////////////// Relationships ///////////////////////////////
        [OneToMany(CascadeOperations = CascadeOperation.All)]      // One to many relationship with Valuation
        public List<PomodoroSet> PomodoroSets { get; set; }

        /////////////////////////////// Constructor ///////////////////////////////
        public FocusRoute()
        {
            InsertedAt = DateTime.Now;
            ModifiedAt = InsertedAt;
        }
    }
}
