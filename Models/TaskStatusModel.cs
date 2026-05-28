using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace todobackendapp.Models
{
    public class TaskStatusModel
    {

        [Table("TaskStatus")]
        public class TaskStatus : BaseModel
        {
            [PrimaryKey("taskStatusId", false)]
            [Column("taskStatusId")]
            public long TaskStatusId { get; set; }

            [Column("status")]
            public string Status { get; set; } = string.Empty;
        }
    }
}
