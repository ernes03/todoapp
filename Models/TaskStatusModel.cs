using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace todobackendapp.Models
{
    [Table("TaskStatus")]
    public class TaskStatusModel : BaseModel
    {
        [PrimaryKey("taskStatusId", false)]
        [Column("taskStatusId")]
        public long TaskStatusId { get; set; }

        [Column("status")]
        public string Status { get; set; } = string.Empty;
        
     
    }
}
