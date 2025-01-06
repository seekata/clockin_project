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

    }
}
